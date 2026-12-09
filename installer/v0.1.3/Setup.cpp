#ifndef UNICODE
#define UNICODE
#endif
#ifndef _UNICODE
#define _UNICODE
#endif
#include <windows.h>
#include <shlobj.h>
#include <objbase.h>
#include <bcrypt.h>
#include <commctrl.h>
#include <string>
#include <vector>
#include <filesystem>
#include <stdexcept>
#include <stdint.h>
#include <algorithm>
#include <cstdio>
namespace fs=std::filesystem;
static HWND window,pathBox,browseButton,installButton,closeButton,details,status,progress,runtimeBox,vulkanBox,sourceBox,sourceBrowse,migrateRadio,upgradeRadio;
struct InstallRequest{std::wstring target,source;bool runtime;bool vulkan;};
static bool busy=false;
static const UINT MSG_TEXT=WM_APP+1,MSG_STATUS=WM_APP+2,MSG_DONE=WM_APP+3;
static const uint64_t payloadSize=18007820ULL;
static const unsigned char payloadHash[32]={0xee,0x65,0x84,0x58,0xe3,0x06,0xba,0xec,0x69,0xd2,0xdd,0x56,0x1f,0x52,0x88,0x9f,0x8d,0x46,0xfa,0xad,0xeb,0x00,0x76,0xcf,0xb9,0xf9,0x0d,0x6f,0xb5,0x77,0x87,0xd4};
struct Failure{std::wstring text;};
static void Need(bool ok,const wchar_t* msg){if(!ok)throw Failure{msg};}
struct Handle{HANDLE h;explicit Handle(HANDLE a=INVALID_HANDLE_VALUE):h(a){}~Handle(){if(h&&h!=INVALID_HANDLE_VALUE)CloseHandle(h);}bool ok()const{return h&&h!=INVALID_HANDLE_VALUE;}void close(){if(ok())CloseHandle(h);h=INVALID_HANDLE_VALUE;}Handle(const Handle&)=delete;};
static void SendText(UINT msg,const std::wstring& s){auto p=new std::wstring(s);if(!PostMessageW(window,msg,0,(LPARAM)p))delete p;}
static std::wstring Quote(const std::wstring& s){std::wstring o=L"\"";size_t n=0;for(wchar_t c:s){if(c==L'\\'){++n;continue;}if(c==L'"')o.append(n*2+1,L'\\');else o.append(n,L'\\');n=0;o+=c;}o.append(n*2,L'\\');o+=L'"';return o;}
static void WriteAll(HANDLE f,const void* ptr,DWORD len){const BYTE* p=(const BYTE*)ptr;while(len){DWORD n=0;Need(WriteFile(f,p,len,&n,nullptr)&&n>0,L"Cannot write temporary installation files. Check available disk space.");p+=n;len-=n;}}
static std::wstring Self(){std::vector<wchar_t> p(32768);DWORD n=GetModuleFileNameW(nullptr,p.data(),(DWORD)p.size());Need(n>0&&n<p.size(),L"Cannot locate installer executable.");return std::wstring(p.data(),n);}
static void ExtractPayload(const fs::path& zip){
 Handle in(CreateFileW(Self().c_str(),GENERIC_READ,FILE_SHARE_READ,nullptr,OPEN_EXISTING,FILE_FLAG_SEQUENTIAL_SCAN,nullptr));Need(in.ok(),L"Cannot read installer.");
 LARGE_INTEGER size;Need(GetFileSizeEx(in.h,&size)&&size.QuadPart>(LONGLONG)payloadSize+16,L"Installer payload missing or incomplete.");
 LARGE_INTEGER off;off.QuadPart=size.QuadPart-16;Need(SetFilePointerEx(in.h,off,nullptr,FILE_BEGIN),L"Cannot locate payload footer.");
 unsigned char footer[16];DWORD got=0;Need(ReadFile(in.h,footer,16,&got,nullptr)&&got==16,L"Invalid payload footer.");
 uint64_t stored=0;memcpy(&stored,footer+8,8);Need(memcmp(footer,"GFR19FUL",8)==0&&stored==payloadSize,L"Incorrect installer payload.");
 off.QuadPart=size.QuadPart-16-(LONGLONG)stored;Need(SetFilePointerEx(in.h,off,nullptr,FILE_BEGIN),L"Cannot seek to payload.");
 Handle out(CreateFileW(zip.c_str(),GENERIC_WRITE,0,nullptr,CREATE_NEW,FILE_ATTRIBUTE_NORMAL,nullptr));Need(out.ok(),L"Cannot create temporary ZIP.");
 std::vector<BYTE> object,buffer(1024*1024);
 BCRYPT_ALG_HANDLE alg=nullptr;BCRYPT_HASH_HANDLE hash=nullptr;
 struct HashGuard{BCRYPT_ALG_HANDLE& a;BCRYPT_HASH_HANDLE& h;~HashGuard(){if(h)BCryptDestroyHash(h);if(a)BCryptCloseAlgorithmProvider(a,0);}} guard{alg,hash};
 Need(BCryptOpenAlgorithmProvider(&alg,BCRYPT_SHA256_ALGORITHM,nullptr,0)==0,L"SHA-256 unavailable.");
 DWORD objectSize=0,cb=0;Need(BCryptGetProperty(alg,BCRYPT_OBJECT_LENGTH,(PUCHAR)&objectSize,sizeof(objectSize),&cb,0)==0,L"SHA-256 initialization failed.");
 object.resize(objectSize);Need(BCryptCreateHash(alg,&hash,object.data(),objectSize,nullptr,0,0)==0,L"SHA-256 initialization failed.");
 uint64_t remaining=stored;unsigned previous=101;
 while(remaining){DWORD want=(DWORD)std::min<uint64_t>(remaining,buffer.size());Need(ReadFile(in.h,buffer.data(),want,&got,nullptr)&&got==want,L"Incomplete embedded ZIP.");Need(BCryptHashData(hash,buffer.data(),got,0)==0,L"SHA-256 failed.");WriteAll(out.h,buffer.data(),got);remaining-=got;unsigned percent=(unsigned)((stored-remaining)*100/stored);if(percent/10!=previous/10){previous=percent;SendText(MSG_STATUS,L"Verifying bundled files: "+std::to_wstring(percent)+L"%");}}
 BYTE actual[32];Need(BCryptFinishHash(hash,actual,32,0)==0&&memcmp(actual,payloadHash,32)==0,L"Embedded ZIP checksum mismatch. Obtain an intact installer.");
}
static void AppendOutput(const char* p,int n){
 // PowerShell wrapper sets UTF-8; buffer complete lines before conversion.
 int count=MultiByteToWideChar(CP_UTF8,0,p,n,nullptr,0);if(count<=0)return;std::wstring s(count,L' ');MultiByteToWideChar(CP_UTF8,0,p,n,&s[0],count);
 std::wstring t;for(size_t i=0;i<s.size();i++){if(s[i]==L'\n'&&(i==0||s[i-1]!=L'\r'))t+=L'\r';t+=s[i];}SendText(MSG_TEXT,t);
}
static DWORD RunDeployment(const fs::path& temp,const std::wstring& target,const std::wstring& source,bool runtime,bool vulkan){
 const char* script=R"PS(param([Parameter(Mandatory=$true)][string]$BtbRoot,[switch]$InstallRuntime,[switch]$EnableVulkan,[string]$OriginalBtbRoot)
$ErrorActionPreference='Stop'
$ProgressPreference='SilentlyContinue'
[Console]::OutputEncoding=New-Object System.Text.UTF8Encoding -ArgumentList $false
try {
 Write-Host 'Extracting verified installation package...'
 $dest=Join-Path $PSScriptRoot 'payload'
 Expand-Archive -LiteralPath (Join-Path $PSScriptRoot 'payload.zip') -DestinationPath $dest
 Write-Host 'Checking original installation, backing up and deploying files...'
 $global:LASTEXITCODE=0
 & (Join-Path $dest 'Install-Release.ps1') -BtbRoot $BtbRoot -OriginalBtbRoot $OriginalBtbRoot -InstallRuntime:$InstallRuntime -EnableVulkan:$EnableVulkan
 if($LASTEXITCODE -eq 2){exit 2}
 if($LASTEXITCODE -ne 0){exit 1}
 Write-Host 'Installation completed successfully.'
 exit 0
} catch {
 Write-Host ('INSTALLATION FAILED: '+$_.Exception.Message)
 exit 1
}
)PS";
 fs::path wrapper=temp/L"Deploy.ps1";
 {Handle f(CreateFileW(wrapper.c_str(),GENERIC_WRITE,0,nullptr,CREATE_NEW,FILE_ATTRIBUTE_NORMAL,nullptr));Need(f.ok(),L"Cannot create deployment script.");WriteAll(f.h,script,(DWORD)strlen(script));}
 wchar_t sys[MAX_PATH];Need(GetSystemDirectoryW(sys,MAX_PATH)>0,L"Cannot locate Windows PowerShell.");
 std::wstring ps=std::wstring(sys)+L"\\WindowsPowerShell\\v1.0\\powershell.exe";
 std::wstring command=Quote(ps)+L" -NoLogo -NoProfile -NonInteractive -ExecutionPolicy Bypass -File "+Quote(wrapper.wstring())+L" -BtbRoot "+Quote(target)+(source.empty()?L"":L" -OriginalBtbRoot "+Quote(source))+(runtime?L" -InstallRuntime":L"")+(vulkan?L" -EnableVulkan":L"");
 SECURITY_ATTRIBUTES sa{sizeof(sa),nullptr,TRUE};HANDLE r=nullptr,w=nullptr;Need(CreatePipe(&r,&w,&sa,0),L"Cannot create progress channel.");Handle reader(r),writer(w);Need(SetHandleInformation(r,HANDLE_FLAG_INHERIT,0),L"Cannot initialize progress channel.");
 Handle input(CreateFileW(L"NUL",GENERIC_READ,FILE_SHARE_READ|FILE_SHARE_WRITE,&sa,OPEN_EXISTING,FILE_ATTRIBUTE_NORMAL,nullptr));Need(input.ok(),L"Cannot initialize installer input.");
 STARTUPINFOW si{};si.cb=sizeof(si);si.dwFlags=STARTF_USESTDHANDLES;si.hStdInput=input.h;si.hStdOutput=w;si.hStdError=w;
 PROCESS_INFORMATION pi{};std::vector<wchar_t> cmd(command.begin(),command.end());cmd.push_back(0);
 Need(CreateProcessW(ps.c_str(),cmd.data(),nullptr,nullptr,TRUE,CREATE_NO_WINDOW,nullptr,temp.c_str(),&si,&pi),L"Cannot launch Windows PowerShell.");
 Handle process(pi.hProcess),thread(pi.hThread);writer.close();input.close();
 char buf[4096];DWORD n;std::string pending;
 while(ReadFile(reader.h,buf,sizeof(buf),&n,nullptr)&&n){pending.append(buf,n);size_t pos=pending.rfind('\n');if(pos!=std::string::npos){AppendOutput(pending.data(),(int)pos+1);pending.erase(0,pos+1);}if(pending.size()>65536){AppendOutput(pending.data(),(int)pending.size());pending.clear();}}
 if(!pending.empty())AppendOutput(pending.data(),(int)pending.size());
 Need(WaitForSingleObject(process.h,INFINITE)==WAIT_OBJECT_0,L"Cannot wait for installation process.");DWORD code=1;Need(GetExitCodeProcess(process.h,&code),L"Cannot read installation result.");return code;
}
static DWORD WINAPI Worker(void* arg){
 InstallRequest req=*(InstallRequest*)arg;delete (InstallRequest*)arg;std::wstring target=req.target;fs::path temp;DWORD result=1;
 try{
  wchar_t tmp[32768];DWORD n=GetTempPathW(32768,tmp);Need(n>0&&n<32768,L"Cannot locate temporary directory.");
  GUID guid;Need(SUCCEEDED(CoCreateGuid(&guid)),L"Cannot create temporary directory identity.");wchar_t id[64];StringFromGUID2(guid,id,64);
  fs::path proposed=fs::path(tmp)/(std::wstring(L"GamingFer-R19-")+id);Need(CreateDirectoryW(proposed.c_str(),nullptr),L"Cannot create temporary directory.");temp=proposed;
  SendText(MSG_STATUS,L"Preparing and verifying core package...");
  ExtractPayload(temp/L"payload.zip");
  SendText(MSG_STATUS,L"Installing BTB core and selected components...");
  result=RunDeployment(temp,target,req.source,req.runtime,req.vulkan);
 }catch(const Failure& e){SendText(MSG_TEXT,L"\r\n"+e.text+L"\r\n");}catch(...){SendText(MSG_TEXT,L"\r\nUnexpected installer error.\r\n");}
 if(!temp.empty()){std::error_code ec;fs::remove_all(temp,ec);if(ec)SendText(MSG_TEXT,L"\r\nTemporary files could not be removed: "+temp.wstring()+L"\r\n");}
 PostMessageW(window,MSG_DONE,result,0);return 0;
}
static void Font(HWND h){SendMessageW(h,WM_SETFONT,(WPARAM)GetStockObject(DEFAULT_GUI_FONT),TRUE);}
static HWND Child(const wchar_t* cls,const wchar_t* text,DWORD style,int x,int y,int w,int h,int id=0,DWORD ex=0){HWND a=CreateWindowExW(ex,cls,text,WS_CHILD|WS_VISIBLE|style,x,y,w,h,window,(HMENU)(INT_PTR)id,GetModuleHandleW(nullptr),nullptr);Font(a);return a;}
static bool Migrating(){return SendMessageW(migrateRadio,BM_GETCHECK,0,0)==BST_CHECKED;}
static void SetBusy(bool b){busy=b;EnableWindow(pathBox,!b);EnableWindow(runtimeBox,!b);EnableWindow(vulkanBox,!b);EnableWindow(browseButton,!b);EnableWindow(installButton,!b);EnableWindow(closeButton,!b);EnableWindow(migrateRadio,!b);EnableWindow(upgradeRadio,!b);EnableWindow(sourceBox,!b&&Migrating());EnableWindow(sourceBrowse,!b&&Migrating());SendMessageW(progress,PBM_SETMARQUEE,b,30);}
static void Browse(HWND target,const wchar_t* title){IFileOpenDialog* d=nullptr;if(FAILED(CoCreateInstance(CLSID_FileOpenDialog,nullptr,CLSCTX_INPROC_SERVER,IID_PPV_ARGS(&d)))){MessageBoxW(window,L"Cannot open folder picker. Enter the BTB path directly.",L"GamingFer Setup",MB_OK|MB_ICONWARNING);return;}DWORD opt=0;d->GetOptions(&opt);d->SetOptions(opt|FOS_PICKFOLDERS|FOS_FORCEFILESYSTEM|FOS_PATHMUSTEXIST);d->SetTitle(title);if(SUCCEEDED(d->Show(window))){IShellItem* item=nullptr;if(SUCCEEDED(d->GetResult(&item))){PWSTR p=nullptr;if(SUCCEEDED(item->GetDisplayName(SIGDN_FILESYSPATH,&p))){SetWindowTextW(target,p);CoTaskMemFree(p);}item->Release();}}d->Release();}
static std::wstring ReadBox(HWND box){int n=GetWindowTextLengthW(box);std::vector<wchar_t> buf(n+1);GetWindowTextW(box,buf.data(),n+1);return std::wstring(buf.data());}
static void Start(){
 try{auto path=ReadBox(pathBox);Need(!path.empty(),L"Choose the x64 installation folder.");auto root=fs::absolute(fs::path(path));Need(!fs::exists(root)||fs::is_directory(root),L"Select a directory, not a file.");std::wstring source;
 if(Migrating()){auto selected=ReadBox(sourceBox);Need(!selected.empty(),L"Choose your existing original 32-bit BTB installation.");auto original=fs::absolute(fs::path(selected));Need(fs::is_directory(original),L"Original installation folder does not exist.");Need(!fs::exists(root)||fs::is_empty(root),L"First-time destination must be a new or empty folder.");Need(fs::exists(original/L"BobsTrackBuilder.exe")&&fs::exists(original/L"BobsBits.dll")&&fs::exists(original/L"BTBXPacker.exe"),L"Select the complete original BTB folder, including XPacker.");source=original.wstring();}
 else{Need(fs::is_regular_file(root/L"GamingFer.BTB.CutBridge.dll"),L"Select an existing GamingFer BTB x64 installation, or use first-time setup.");}
 SetWindowTextW(details,L"");SetBusy(true);auto arg=new InstallRequest{root.wstring(),source,SendMessageW(runtimeBox,BM_GETCHECK,0,0)==BST_CHECKED,SendMessageW(vulkanBox,BM_GETCHECK,0,0)==BST_CHECKED};Handle t(CreateThread(nullptr,0,Worker,arg,0,nullptr));if(!t.ok()){delete arg;SetBusy(false);throw Failure{L"Cannot start installation."};}
 }catch(const Failure& e){MessageBoxW(window,e.text.c_str(),L"GamingFer Setup",MB_OK|MB_ICONWARNING);}catch(...){MessageBoxW(window,L"Cannot access the selected folder.",L"GamingFer Setup",MB_OK|MB_ICONWARNING);}
}
static LRESULT CALLBACK Wnd(HWND h,UINT m,WPARAM w,LPARAM l){
 switch(m){
 case WM_CREATE:{
 window=h;
 Child(L"STATIC",L"GamingFer | BTB x64 v0.1.3 Full Migration Setup",0,20,16,620,24);
 migrateRadio=Child(L"BUTTON",L"First-time installation: copy my original 32-bit BTB",WS_TABSTOP|WS_GROUP|BS_AUTORADIOBUTTON,20,45,620,24,108);
 upgradeRadio=Child(L"BUTTON",L"Update an existing GamingFer BTB x64 installation",WS_TABSTOP|BS_AUTORADIOBUTTON,20,72,620,24,109);
 SendMessageW(migrateRadio,BM_SETCHECK,BST_CHECKED,0);
 Child(L"STATIC",L"Original 32-bit BTB installation (required for first-time setup)",WS_GROUP,20,106,620,22);
 sourceBox=Child(L"EDIT",L"",WS_TABSTOP|ES_AUTOHSCROLL,20,132,510,27,110,WS_EX_CLIENTEDGE);
 sourceBrowse=Child(L"BUTTON",L"Browse...",WS_TABSTOP,540,132,100,27,111);
 Child(L"STATIC",L"Destination for BTB x64 (new or empty folder for first-time setup)",0,20,169,620,22);
 wchar_t local[MAX_PATH];std::wstring initial=L"";if(SUCCEEDED(SHGetFolderPathW(nullptr,CSIDL_LOCAL_APPDATA,nullptr,SHGFP_TYPE_CURRENT,local)))initial=std::wstring(local)+L"\\GamingFer\\BTBx64";
 pathBox=Child(L"EDIT",initial.c_str(),WS_TABSTOP|ES_AUTOHSCROLL,20,195,510,27,101,WS_EX_CLIENTEDGE);
 browseButton=Child(L"BUTTON",L"Browse...",WS_TABSTOP,540,195,100,27,102);
 Child(L"STATIC",L"Use a legitimately obtained original installation. All files are copied; the original remains unchanged. Close BTB, XPacker, Blender and Gmsh.",0,20,230,620,42);
 runtimeBox=Child(L"BUTTON",L"Verify and install required dependencies (Blender, RBR exporter, Gmsh)",WS_TABSTOP|BS_AUTOCHECKBOX,20,278,620,24,106);
 SendMessageW(runtimeBox,BM_SETCHECK,BST_CHECKED,0);
 Child(L"STATIC",L"Required for Aerial Raster, native RBR export and Gmsh meshing.",0,20,305,620,24);
 vulkanBox=Child(L"BUTTON",L"Enable Vulkan rendering (bundled DXVK 3.2 x64)",WS_TABSTOP|BS_AUTOCHECKBOX,20,332,620,24,107);
 SendMessageW(vulkanBox,BM_SETCHECK,BST_CHECKED,0);
 Child(L"STATIC",L"Requires compatible GPU driver. Uncheck to preserve compatible graphics settings.",0,20,359,620,26);
 status=Child(L"STATIC",L"Ready",0,20,392,620,23);
 progress=Child(PROGRESS_CLASSW,L"",PBS_MARQUEE,20,420,620,17);
 details=Child(L"EDIT",L"",ES_MULTILINE|ES_READONLY|ES_AUTOVSCROLL|WS_VSCROLL,20,449,620,160,103,WS_EX_CLIENTEDGE);
 SendMessageW(details,EM_SETLIMITTEXT,200000,0);
 installButton=Child(L"BUTTON",L"Install",WS_TABSTOP|BS_DEFPUSHBUTTON,423,625,105,32,104);
 closeButton=Child(L"BUTTON",L"Close",WS_TABSTOP,535,625,105,32,105);
 return 0;}
 case WM_COMMAND:if(!busy){switch(LOWORD(w)){case 102:Browse(pathBox,L"Choose x64 installation folder");break;case 111:Browse(sourceBox,L"Choose original 32-bit BTB installation folder");break;case 108:case 109:SetBusy(false);break;case 104:Start();break;case 105:DestroyWindow(h);break;}}return 0;
 case MSG_TEXT:{auto s=(std::wstring*)l;int n=GetWindowTextLengthW(details);if(n>150000){SendMessageW(details,EM_SETSEL,0,n-100000);SendMessageW(details,EM_REPLACESEL,FALSE,(LPARAM)L"");}n=GetWindowTextLengthW(details);SendMessageW(details,EM_SETSEL,n,n);SendMessageW(details,EM_REPLACESEL,FALSE,(LPARAM)s->c_str());delete s;return 0;}
 case MSG_STATUS:{auto s=(std::wstring*)l;SetWindowTextW(status,s->c_str());delete s;return 0;}
 case MSG_DONE:SetBusy(false);SetWindowTextW(status,w==0?L"Installation complete.":w==2?L"Core installed; selected setup incomplete.":L"Installation failed.");
 MessageBoxW(h,w==0?L"BTB installation completed successfully.":w==2?L"BTB core installed. Selected dependency or Vulkan setup incomplete; see details and retry.":L"Installation failed. Review the details in the installer window.",L"GamingFer Setup",MB_OK|(w==0?MB_ICONINFORMATION:MB_ICONWARNING));return 0;
 case WM_CLOSE:if(busy){MessageBoxW(h,L"Installation is running. Closing is disabled to protect the deployment.",L"GamingFer Setup",MB_OK|MB_ICONINFORMATION);return 0;}DestroyWindow(h);return 0;
 case WM_DESTROY:PostQuitMessage(0);return 0;
 }return DefWindowProcW(h,m,w,l);
}
int WINAPI wWinMain(HINSTANCE inst,HINSTANCE,LPWSTR,int show){
 Handle singleton(CreateMutexW(nullptr,TRUE,L"Local\\GamingFer-BTB-R19-Full-Setup"));if(!singleton.ok()||GetLastError()==ERROR_ALREADY_EXISTS){MessageBoxW(nullptr,L"Another GamingFer installer is running.",L"GamingFer Setup",MB_OK|MB_ICONWARNING);return 1;}
 HRESULT co=CoInitializeEx(nullptr,COINIT_APARTMENTTHREADED|COINIT_DISABLE_OLE1DDE);INITCOMMONCONTROLSEX ic{sizeof(ic),ICC_PROGRESS_CLASS};InitCommonControlsEx(&ic);
 WNDCLASSW wc{};wc.lpfnWndProc=Wnd;wc.hInstance=inst;wc.hCursor=LoadCursorW(nullptr,IDC_ARROW);wc.hbrBackground=(HBRUSH)(COLOR_BTNFACE+1);wc.hIcon=LoadIconW(inst,MAKEINTRESOURCEW(101));if(!wc.hIcon)wc.hIcon=LoadIconW(nullptr,IDI_APPLICATION);wc.lpszClassName=L"GamingFerR19Setup";RegisterClassW(&wc);
 RECT r{0,0,660,675};AdjustWindowRect(&r,WS_OVERLAPPED|WS_CAPTION|WS_SYSMENU|WS_MINIMIZEBOX,FALSE);
 HWND h=CreateWindowW(wc.lpszClassName,L"GamingFer BTB - Migration Installer",WS_OVERLAPPED|WS_CAPTION|WS_SYSMENU|WS_MINIMIZEBOX,CW_USEDEFAULT,CW_USEDEFAULT,r.right-r.left,r.bottom-r.top,nullptr,nullptr,inst,nullptr);
 if(!h){if(SUCCEEDED(co))CoUninitialize();return 1;}
 HICON small=(HICON)LoadImageW(inst,MAKEINTRESOURCEW(101),IMAGE_ICON,GetSystemMetrics(SM_CXSMICON),GetSystemMetrics(SM_CYSMICON),LR_SHARED);if(small)SendMessageW(h,WM_SETICON,ICON_SMALL,(LPARAM)small);ShowWindow(h,show);UpdateWindow(h);MSG m{};int result;while((result=GetMessageW(&m,nullptr,0,0))>0){if(!IsDialogMessageW(h,&m)){TranslateMessage(&m);DispatchMessageW(&m);}}if(SUCCEEDED(co))CoUninitialize();return result<0?1:(int)m.wParam;
}
