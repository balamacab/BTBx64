from pathlib import Path
import hashlib,json,re,zipfile,struct,shutil
p=Path('payload');old=Path('../unified-20261208-r19-public-release/payload')
sha=lambda f:hashlib.sha256(f.read_bytes()).hexdigest()
m=json.loads((p/'GamingFer.BTB.Version.json').read_text())
original=m['target'].copy()
# Existing 37 functional components preserved byte-for-byte.
for n,h in original.items(): assert sha(p/Path(n).name)==h
extra=['GamingFer.BTB.GeoTIFF.dll','SharpDX.dll','SharpDX.Direct3D9.dll','ICSharpCode.SharpZipLib.dll']
for n in extra:m['target'][n]=sha(p/n)
m.update(version='v0.1.1',build='R19 Full Installer',status='R19 unchanged; fresh installation supported; native Windows first-launch validation pending')
(p/'GamingFer.BTB.Version.json').write_text(json.dumps(m,indent=2)+'\n')
s=(p/'Install-Release.ps1').read_text()
# Existing historical path remains protected; fresh path only when no files exist.
s=s.replace('$root=(Resolve-Path -LiteralPath $BtbRoot).Path',"""$root=[IO.Path]::GetFullPath($BtbRoot)
if(Test-Path -LiteralPath $root -PathType Leaf){throw 'Installation destination is a file.'}
if(!(Test-Path -LiteralPath $root -PathType Container)){New-Item -ItemType Directory -Path $root -Force | Out-Null}
$root=(Resolve-Path -LiteralPath $root).Path
$fresh=@(Get-ChildItem -LiteralPath $root -Force).Count -eq 0
if($fresh){Write-Host 'Fresh standalone installation into an empty directory.'}""")
a="""foreach($name in @('BobsTrackBuilder.exe','BobsBits.dll','GamingFer.BTB.CutBridge.dll')){Assert-X64 (Join-Path $root $name)}
if(!(Test-Path -LiteralPath (Join-Path $root 'ICSharpCode.SharpZipLib.dll'))){throw 'Existing compatible BTB runtime (SharpZipLib) required.'}"""
assert a in s
s=s.replace(a,"""if(!$fresh){
 foreach($name in @('BobsTrackBuilder.exe','BobsBits.dll','GamingFer.BTB.CutBridge.dll')){Assert-X64 (Join-Path $root $name)}
}
foreach($name in @('BobsTrackBuilder.exe','BobsBits.dll','GamingFer.BTB.CutBridge.dll','BTBXPacker.exe')){Assert-X64 (Join-Path $PSScriptRoot $name)}""")
# Maintain old map for compatibility and add exact v0.1.1 support; guard new libraries separately.
# Existing old $targetPrograms already accepts v0.1.0 exact; keep original program map unmodified.
s=s.replace('if(!$compatible){Assert-Legacy}','if(!$fresh -and !$compatible){Assert-Legacy}')
s=s.replace('& (Join-Path $PSScriptRoot \'Check-System.ps1\') -BtbRoot $root -InstallRuntime:$InstallRuntime',"""# Runtime dependencies already supplied by this installer; refuse unknown parallel binaries.
$added=@{"""+';'.join("'"+n+"'='"+m['target'][n]+"'" for n in extra)+"""}
foreach($n in $added.Keys){
 $h=Hash-File (Join-Path $root $n)
 if($h -ne 'MISSING' -and $h -ne $added[$n]){throw "Unknown installed dependency: $n ($h). Use a new empty folder."}
}
& (Join-Path $PSScriptRoot 'Check-System.ps1') -BtbRoot $root -InstallRuntime
& (Join-Path $PSScriptRoot 'Setup-DirectX.ps1') -BtbRoot $root""")
# Upgrade installs retain all existing user XPacks, including full original Default/Common.
s=s.replace("$h=Hash-File $dest\n  if($h -ne $payloadHashes[$n])", "$h=Hash-File $dest\n  if($n -like 'XPacks/*' -and $h -ne 'MISSING'){continue}\n  if($h -ne $payloadHashes[$n])")
s=s.replace("foreach($n in $payloadHashes.Keys){$rel=if", "foreach($n in $payloadHashes.Keys){if($n -like 'XPacks/*' -and !$fresh -and (Test-Path -LiteralPath (Join-Path $root $n) -PathType Leaf)){continue};$rel=if")
s=s.replace(" # Recheck controlled binaries after acquiring the lock.", """ # A fresh installation must still be empty except for our lock; prevent a race.
 if($fresh -and @(Get-ChildItem -LiteralPath $root -Force | Where-Object {$_.Name -ne 'GamingFer.BTB.Install.lock'}).Count -ne 0){throw 'Fresh destination changed during prerequisite setup.'}
 foreach($n in $added.Keys){$h=Hash-File (Join-Path $root $n);if($h -ne 'MISSING' -and $h -ne $added[$n]){throw "Concurrent dependency change: $n"}}
 # Recheck controlled binaries after acquiring the lock.""")
# Avoid disabling or replacing known existing configurations; on a fresh unsupported GPU use D3D9.
s=s.replace("Write-Warning ('VULKAN SETUP INCOMPLETE: '+$_.Exception.Message);$partial=$true", "Write-Warning ('Vulkan unavailable; existing or native Direct3D 9 configuration retained: '+$_.Exception.Message)")
s=s.replace("backup/V010-before-","backup/V011-before-")
# Use same release documentation with corrected installation note.
notes='''# GamingFer BTBx64 v0.1.1 — R19 full installer

This release corrects the v0.1.0 installer, which incorrectly required a previous BTB x64 installation.

- Install into a new or empty folder, or upgrade a known supported installation.
- Includes the unchanged R19 application, XPacker, GeoTIFF, SharpDX and SharpZipLib runtime libraries and their applicable notices.
- Provides minimal independently generated Default and Common starter XPacks (basic tarmac, concrete and grass; not the original commercial asset library). Existing XPacks are preserved.
- Automatically provisions missing Microsoft DirectX legacy runtimes and Windows .NET prerequisites; Blender, the RBR exporter and Gmsh are downloaded from their verified publisher archives when selected (default).
- DXVK remains optional and selected by default. A failed Vulkan probe preserves native Direct3D 9 or the existing graphics configuration.
- No prior BTB x64 installation or GamingFer login required. Internet access and administrator approval may be required for system prerequisites.
- Experimental build; fresh directory file deployment is tested, but interactive Windows first launch, GDI+ starter icons, runtime downloads/install and GPU behavior have not been tested on a clean Windows machine. No original private installation snapshot or commercial asset library is included. Existing licensing requirements are not altered.

Download **GamingFer-BTB-v0.1.1-R19-Full-Setup.exe**.
'''
Path('RELEASE-NOTES.md').write_text(notes)
Path('CHANGELOG.md').write_text(notes+'\n## Previous R19 release history\n\n'+Path('CHANGELOG.md').read_text())
shutil.copy2('CHANGELOG.md',p/'CHANGELOG.md')
(p/'README.txt').write_text(notes)
d=json.loads((p/'DEPENDENCIES.json').read_text())
d.update(release='v0.1.1',build=m['build'],previous_release='v0.1.0',status=m['status'],managed_components=m['target'])
d['dependencies']=[x for x in d['dependencies'] if x['name']!='Legacy BTB runtime / SharpZipLib']
d['dependencies'] += [
 dict(name='SharpZipLib',version='0.85.5.452',sha256=sha(p/'ICSharpCode.SharpZipLib.dll'),source='https://github.com/icsharpcode/SharpZipLib/tree/0.85.5.452',source_commit='5d725ae8d37fcf92f7ffc94c72f34066ee4926cf',license='GPL with linking exception; source archive and notice provided',distribution='bundled exact existing tested runtime'),
 dict(name='SharpDX',version='2.4.0.0',sha256=sha(p/'SharpDX.dll'),direct3d9_sha256=sha(p/'SharpDX.Direct3D9.dll'),license='MIT',distribution='bundled exact prior port dependencies'),
 dict(name='GeoTIFF bridge',sha256=sha(p/'GamingFer.BTB.GeoTIFF.dll'),distribution='bundled unchanged legacy helper referenced by BTB',license='libtiff/zlib notices included'),
 dict(name='DirectX End-User Runtimes June 2010',url='https://download.microsoft.com/download/8/4/A/84A35BF1-DAFE-4AE8-82AF-AD2AE20B6B14/directx_Jun2010_redist.exe',sha256='053f76dcbb28802e23341b6a787e3b0791c0fa5c8d4d011b1044172dbf89c73b',distribution='official download on demand, verified SHA256',setup='Setup-DirectX.ps1'),
 dict(name='Starter XPacks',distribution='original minimal GamingFer placeholders, preserve existing libraries',files={f.name:sha(f) for f in (p/'XPacks').glob('*.zip')})]
d['payload_sha256']={f.relative_to(p).as_posix():sha(f) for f in sorted(p.rglob('*')) if f.is_file() and f.name not in ['DEPENDENCIES.json','Install-Release.ps1']}
(p/'DEPENDENCIES.json').write_text(json.dumps(d,indent=2)+'\n')
shutil.copy2(p/'DEPENDENCIES.json','DEPENDENCIES.json')
ph={f.relative_to(p).as_posix():sha(f) for f in sorted(p.rglob('*')) if f.is_file() and f.name!='Install-Release.ps1'}
start=s.index('$payloadHashes=');end=s.index('\nfunction Reset-DeploymentLogs',start)
s=s[:start]+"$payloadHashes=@{"+';'.join("'"+n+"'='"+h+"'" for n,h in ph.items())+"}"+s[end:]
(p/'Install-Release.ps1').write_text(s)
# GUI: no mandatory existing base, nonexisting path accepted; PowerShell guard handles nonempty directories.
launcher=Path('Setup.cpp');s=launcher.read_text()
start=s.index(' try{Need(!path.empty(),L"Select the BTB x64 folder first.");');end=s.index(' SetWindowTextW(details',start)
s=s[:start]+''' try{Need(!path.empty(),L"Choose the installation folder.");auto root=fs::absolute(fs::path(path));Need(!fs::exists(root)||fs::is_directory(root),L"Select a directory, not a file.");path=root.wstring();
'''+s[end:]
s=s.replace('Select existing BTB x64 installation','Choose installation folder').replace('Select your existing BTB x64 folder. BTB and XPacker included; portable dependencies downloaded separately.','Choose a new or empty folder, or an existing compatible BTB x64 installation.').replace('GamingFer | BTB x64 v0.1.0 Setup','GamingFer | BTB x64 v0.1.1 Full Setup').replace('GFR19ON1','GFR19FUL').replace('GamingFer-BTB-R19-Setup','GamingFer-BTB-R19-Full-Setup')
# Default per-user writable installation folder.
s=s.replace('pathBox=Child(L"EDIT",L"",','wchar_t local[MAX_PATH];std::wstring initial=L"";if(SUCCEEDED(SHGetFolderPathW(nullptr,CSIDL_LOCAL_APPDATA,nullptr,SHGFP_TYPE_CURRENT,local)))initial=std::wstring(local)+L"\\\\GamingFer\\\\BTBx64";\n pathBox=Child(L"EDIT",initial.c_str(),')
with zipfile.ZipFile('payload.zip','w',zipfile.ZIP_DEFLATED,compresslevel=6) as z:
 for f in sorted(p.rglob('*')):
  if f.is_file():z.write(f,f.relative_to(p).as_posix())
with zipfile.ZipFile('payload.zip') as z:
 assert z.testzip() is None
 for n,h in ph.items():assert hashlib.sha256(z.read(n)).hexdigest()==h
h=sha(Path('payload.zip'))
s=re.sub(r'payloadSize=\d+ULL',f'payloadSize={Path("payload.zip").stat().st_size}ULL',s)
s=re.sub(r'payloadHash\[32\]=\{[^}]+\}','payloadHash[32]={'+','.join('0x'+h[i:i+2] for i in range(0,64,2))+'}',s)
launcher.write_text(s)
print('PASS all 37 original program hashes + 4 runtime files; payload',h)
