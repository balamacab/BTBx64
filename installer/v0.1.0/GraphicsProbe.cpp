#include <windows.h>
#include <d3d9.h>
#include <cstdio>
#include <cwchar>
#include <string>
int wmain(int argc,wchar_t** argv){
 if(argc==2 && !wcscmp(argv[1],L"--cuda")){
  HMODULE m=LoadLibraryExW(L"nvcuda.dll",nullptr,LOAD_LIBRARY_SEARCH_SYSTEM32);
  if(!m){puts("CUDA driver not installed.");return 2;}
  auto init=(int(WINAPI*)(unsigned))GetProcAddress(m,"cuInit");
  auto ver=(int(WINAPI*)(int*))GetProcAddress(m,"cuDriverGetVersion");
  auto cnt=(int(WINAPI*)(int*))GetProcAddress(m,"cuDeviceGetCount");
  int v=0,n=0;int ok=init&&ver&&cnt&&init(0)==0&&ver(&v)==0&&cnt(&n)==0&&n>0;
  printf("CUDA driver API %d, devices %d; CUDA 12.4 target.\n",v,n);
  FreeLibrary(m);return ok&&v>=12040?0:2;
 }
 if(argc!=3 || wcscmp(argv[1],L"--dxvk"))return 3;
 SetEnvironmentVariableW(L"DXVK_HUD",L"0");SetEnvironmentVariableW(L"DXVK_LOG_PATH",L"none");
 wchar_t path[32768];DWORD n=GetFullPathNameW(argv[2],32768,path,nullptr);if(!n||n>=32768)return 3;
 HMODULE m=LoadLibraryExW(path,nullptr,LOAD_LIBRARY_SEARCH_DLL_LOAD_DIR|LOAD_LIBRARY_SEARCH_SYSTEM32);
 if(!m){printf("DXVK DLL load failed: %lu\n",GetLastError());return 2;}
 auto create=(IDirect3D9*(WINAPI*)(UINT))GetProcAddress(m,"Direct3DCreate9");
 HWND hwnd=CreateWindowExW(0,L"STATIC",L"GamingFer graphics probe",WS_OVERLAPPEDWINDOW,0,0,64,64,nullptr,nullptr,GetModuleHandleW(nullptr),nullptr);
 IDirect3D9* d=create&&hwnd?create(D3D_SDK_VERSION):nullptr;IDirect3DDevice9* dev=nullptr;
 HRESULT hr=E_FAIL;
 if(d){
  D3DPRESENT_PARAMETERS pp{};pp.Windowed=TRUE;pp.SwapEffect=D3DSWAPEFFECT_DISCARD;pp.hDeviceWindow=hwnd;pp.BackBufferWidth=64;pp.BackBufferHeight=64;pp.BackBufferFormat=D3DFMT_UNKNOWN;pp.PresentationInterval=D3DPRESENT_INTERVAL_IMMEDIATE;
  for(UINT a=0;a<d->GetAdapterCount()&&!dev;a++){
   hr=d->CreateDevice(a,D3DDEVTYPE_HAL,hwnd,D3DCREATE_HARDWARE_VERTEXPROCESSING|D3DCREATE_MULTITHREADED,&pp,&dev);
   if(FAILED(hr))hr=d->CreateDevice(a,D3DDEVTYPE_HAL,hwnd,D3DCREATE_SOFTWARE_VERTEXPROCESSING|D3DCREATE_MULTITHREADED,&pp,&dev);
  }
  if(dev){hr=dev->Clear(0,nullptr,D3DCLEAR_TARGET,D3DCOLOR_XRGB(0,0,0),1,0);if(SUCCEEDED(hr))hr=dev->BeginScene();if(SUCCEEDED(hr))hr=dev->EndScene();dev->Release();}
  d->Release();
 }
 if(hwnd)DestroyWindow(hwnd);FreeLibrary(m);
 printf("DXVK D3D9 device/clear/scene probe: 0x%08lx\n",(unsigned long)hr);
 return SUCCEEDED(hr)?0:2;
}
