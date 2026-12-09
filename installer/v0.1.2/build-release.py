from pathlib import Path
import hashlib,json,re,zipfile,shutil
p=Path('payload'); prev=Path('../unified-20261209-r19-standalone/payload')
n='GamingFer.BTB.CutBridge.dll'
sha=lambda f:hashlib.sha256(f.read_bytes()).hexdigest()
old='1e268b9513e6eafb2ca595348a47a5ab63e1de981bfdec6dcc71853aafe2c33d'
new='59c9d1854256ec794834e07498ae2a5db17f0a94ffb1de4ea9803486f1360234'
assert sha(p/n)==old
src=Path('../mesh-parameter-audit/delivery/public')/n
assert sha(src)==new
shutil.copyfile(src,p/n)
m=json.loads((p/'GamingFer.BTB.Version.json').read_text())
assert m['target'][n]==old
m['target'][n]=new
m.update(version='v0.1.2',build='R19 Terrain Fix Full Installer',status='Terrain reflection correction; native boundary regression and standalone file deployment tested; Windows interactive validation pending')
(p/'GamingFer.BTB.Version.json').write_text(json.dumps(m,indent=2)+'\n')
notes="""# GamingFer BTBx64 v0.1.2 — R19 Terrain Fix Full Installer

- Replaces fragile terrain generation reflection metadata tokens with exact method signatures, preventing parameter-count mismatch when method metadata changes.
- Provides an English diagnostic for the specific parameter-count error.
- Retains the complete standalone Windows x64 installer, XPacker, minimal starter XPacks, required runtime libraries, optional Vulkan and portable dependency setup from v0.1.1. No prior BTB installation or GamingFer login required.
- Preserves all other R19 program binaries, existing user assets and configurations. Development diagnostic logging remains disabled.
- Native boundary and multi-panel tests passed against the corrected binaries. The reported private R23 failure was reproduced; the original public R19 test fixture did not reproduce it. Actual interactive Windows terrain generation and first launch remain unverified. Internet access and administrator approval may be required for system prerequisites. Original commercial asset libraries are not included.

Download **GamingFer-BTB-v0.1.2-R19-Full-Setup.exe**.
"""
Path('RELEASE-NOTES.md').write_text(notes)
(p/'README.txt').write_text(notes)
(p/'CHANGELOG.md').write_text(notes+'\n## Previous release history\n\n'+(prev/'CHANGELOG.md').read_text())
shutil.copyfile(p/'CHANGELOG.md','CHANGELOG.md')
d=json.loads((p/'DEPENDENCIES.json').read_text())
d.update(release=m['version'],build=m['build'],previous_release='v0.1.1',status=m['status'],managed_components=m['target'])
d['payload_sha256']={f.relative_to(p).as_posix():sha(f) for f in sorted(p.rglob('*')) if f.is_file() and f.name not in ['DEPENDENCIES.json','Install-Release.ps1']}
(p/'DEPENDENCIES.json').write_text(json.dumps(d,indent=2)+'\n')
shutil.copyfile(p/'DEPENDENCIES.json','DEPENDENCIES.json')
s=(p/'Install-Release.ps1').read_text()
line=re.search(r'^\$targetPrograms=.*$',s,re.M).group()
assert old in line
s=s.replace(line,line.replace('$targetPrograms','$basePublicV011')+'\n'+line.replace(old,new),1)
s=s.replace('$baseHistory13,$baseR19)', '$baseHistory13,$baseR19,$basePublicV011)')
s=re.sub(r"(?m)^'GamingFer\.BTB\.CutBridge\.dll'=@\(",lambda m:m[0]+"'"+new+"',",s,count=1)
assert new in s and '$basePublicV011)' in s
s=s.replace('backup/V011-before-','backup/V012-before-')
ph={f.relative_to(p).as_posix():sha(f) for f in sorted(p.rglob('*')) if f.is_file() and f.name!='Install-Release.ps1'}
s=re.sub(r'(?m)^\$payloadHashes=.*$',lambda _: '$payloadHashes=@{'+ ';'.join("'"+n+"'='"+h+"'" for n,h in ph.items())+'}',s,count=1)
(p/'Install-Release.ps1').write_text(s)
a={f.relative_to(prev).as_posix():sha(f) for f in prev.rglob('*') if f.is_file()}
b={f.relative_to(p).as_posix():sha(f) for f in p.rglob('*') if f.is_file()}
assert a.keys()==b.keys()
diff={k for k in a if a[k]!=b[k]}
assert diff=={n,'GamingFer.BTB.Version.json','README.txt','CHANGELOG.md','DEPENDENCIES.json','Install-Release.ps1'},diff
for k,h in m['target'].items():assert sha(p/Path(k).name)==h
with zipfile.ZipFile('payload.zip','w',zipfile.ZIP_DEFLATED,compresslevel=6) as z:
 for f in sorted(p.rglob('*')):
  if f.is_file():z.write(f,f.relative_to(p).as_posix())
with zipfile.ZipFile('payload.zip') as z:
 assert z.testzip() is None
 assert set(z.namelist())==set(b)
 for k,h in b.items():assert hashlib.sha256(z.read(k)).hexdigest()==h
z=Path('payload.zip');h=sha(z)
s=Path('Setup.cpp').read_text().replace('v0.1.1','v0.1.2')
s=re.sub(r'payloadSize=\d+ULL',f'payloadSize={z.stat().st_size}ULL',s)
s=re.sub(r'payloadHash\[32\]=\{[^}]+\}','payloadHash[32]={'+','.join('0x'+h[i:i+2] for i in range(0,64,2))+'}',s)
Path('Setup.cpp').write_text(s)
print('PASS exact payload comparison, 40 other controlled components unchanged;',len(b),'files; zip SHA256',h)
