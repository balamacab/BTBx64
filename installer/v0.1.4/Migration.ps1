# First-time installation from a user-supplied local BTB 32-bit directory.
function Get-InstallPath([string]$Path) {
 if([string]::IsNullOrWhiteSpace($Path) -or ![IO.Path]::IsPathRooted($Path)){throw 'Select an absolute installation folder.'}
 $p=[IO.Path]::GetFullPath($Path);$r=[IO.Path]::GetPathRoot($p)
 if($p.TrimEnd([char[]]@('/','\')) -eq $r.TrimEnd([char[]]@('/','\'))){throw 'Do not select a drive root.'}
 if([Environment]::OSVersion.Platform -eq [PlatformID]::Win32NT -and $p -notmatch '^[A-Za-z]:\\'){throw 'Select a local Windows drive folder.'}
 return $p.TrimEnd([char[]]@('/','\'))
}
function Assert-PlainPath([string]$Path) {
 $p=$Path
 while($p){
  $i=Get-Item -LiteralPath $p -Force -ErrorAction SilentlyContinue
  if($i -and ($i.Attributes -band [IO.FileAttributes]::ReparsePoint)){throw "Junctions and symbolic links are not supported: $p"}
  if($i -and !$i.PSIsContainer){throw "Not a directory: $p"}
  $parent=[IO.Directory]::GetParent($p);$p=if($parent){$parent.FullName}else{$null}
 }
}
function Get-CanonicalInstallPath([string]$Path) {
 Assert-PlainPath $Path
 if([Environment]::OSVersion.Platform -ne [PlatformID]::Win32NT){return $Path}
 if(!('GamingFer.InstallPathIdentity' -as [type])){
 Add-Type -TypeDefinition @'
using System;
using System.Text;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
namespace GamingFer {
 public static class InstallPathIdentity {
 [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]
 static extern SafeFileHandle CreateFile(string p,uint a,uint s,IntPtr x,uint c,uint f,IntPtr t);
 [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]
 static extern uint GetFinalPathNameByHandle(SafeFileHandle h,StringBuilder p,uint n,uint f);
 public static string Resolve(string p) {
  using(var h=CreateFile(p,0,7,IntPtr.Zero,3,0x02000000,IntPtr.Zero)){
   if(h.IsInvalid)throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
   var b=new StringBuilder(32768);uint n=GetFinalPathNameByHandle(h,b,(uint)b.Capacity,1);
   if(n==0||n>=b.Capacity)throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
   return b.ToString();
  }
 }
 }
}
'@
 }
 $p=$Path;$tail=@()
 while(!(Test-Path -LiteralPath $p -PathType Container)){
  $part=[IO.Path]::GetFileName($p)
  if($part.EndsWith('.') -or $part.EndsWith(' ')){throw 'Invalid Windows folder name.'}
  $tail=@($part)+$tail;$p=[IO.Directory]::GetParent($p).FullName
 }
 $actual=[GamingFer.InstallPathIdentity]::Resolve($p)
 foreach($part in $tail){$actual=[IO.Path]::Combine($actual,$part)}
 return $actual.TrimEnd([char[]]@('/','\'))
}
function Assert-SeparatePaths([string]$Source,[string]$Destination) {
 $a=Get-CanonicalInstallPath $Source;$b=Get-CanonicalInstallPath $Destination
 $sep=[string][IO.Path]::DirectorySeparatorChar
 if($a.Equals($b,[StringComparison]::OrdinalIgnoreCase) -or $a.StartsWith($b+$sep,[StringComparison]::OrdinalIgnoreCase) -or $b.StartsWith($a+$sep,[StringComparison]::OrdinalIgnoreCase)){throw 'Source and destination must be separate, non-nested directories.'}
}
function Get-PEMachine([string]$Path) {
 if(!(Test-Path -LiteralPath $Path -PathType Leaf)){throw "Required original BTB file missing: $Path"}
 $s=[IO.File]::OpenRead($Path);$r=New-Object IO.BinaryReader($s)
 try{
  if($s.Length -lt 64 -or $r.ReadUInt16() -ne 0x5A4D){throw "Invalid PE file: $Path"}
  $s.Position=60;$offset=$r.ReadInt32()
  if($offset -lt 64 -or $offset -gt $s.Length-26){throw "Invalid PE offset: $Path"}
  $s.Position=$offset;if($r.ReadUInt32() -ne 0x4550){throw "Invalid PE signature: $Path"}
  $machine=$r.ReadUInt16();$s.Position=$offset+24;$magic=$r.ReadUInt16()
  if(($machine -eq 0x14c -and $magic -eq 0x10b) -or ($machine -eq 0x8664 -and $magic -eq 0x20b)){return $machine}
  throw "Unsupported executable architecture: $Path"
 }finally{$r.Dispose()}
}
function Assert-PacenoteCatalog([string]$Root) {
 $folder=Join-Path $Root 'Pacenotes';$path=Join-Path $folder 'Pacenotes.xml'
 if(!(Test-Path -LiteralPath $path -PathType Leaf)){throw 'Original Pacenotes/Pacenotes.xml is missing. Select a complete BTB installation.'}
 Assert-PlainPath $folder
 if((Get-Item -LiteralPath $path -Force).Attributes -band [IO.FileAttributes]::ReparsePoint){throw 'Pacenotes catalog must be a regular file.'}
 $settings=New-Object System.Xml.XmlReaderSettings;$settings.DtdProcessing=[System.Xml.DtdProcessing]::Prohibit;$settings.XmlResolver=$null
 $reader=[Xml.XmlReader]::Create($path,$settings);$doc=New-Object Xml.XmlDocument;$doc.XmlResolver=$null
 try{$doc.Load($reader)}finally{$reader.Dispose()}
 $types=@{}
 foreach($node in $doc.DocumentElement.ChildNodes){
  if($node.NodeType -ne [Xml.XmlNodeType]::Element){throw 'Invalid Pacenotes catalog entry.'}
  foreach($field in @('name','type','filename','rbr_type')){if(!$node[$field] -or [string]::IsNullOrWhiteSpace($node[$field].InnerText)){throw "Pacenotes entry missing $field."}}
  $type=$node['type'].InnerText;$types[$type]=$true
  $filename=$node['filename'].InnerText
  if([IO.Path]::IsPathRooted($filename)){throw 'Pacenote texture must be inside the copied installation.'}
  $tex=[IO.Path]::GetFullPath((Join-Path $folder $filename));$prefix=$folder+[IO.Path]::DirectorySeparatorChar
  if(!$tex.StartsWith($prefix,[StringComparison]::OrdinalIgnoreCase) -or !(Test-Path -LiteralPath $tex -PathType Leaf)){throw "Missing or external Pacenote texture: $filename"}
  Assert-PlainPath (Split-Path -Parent $tex)
  if((Get-Item -LiteralPath $tex -Force).Attributes -band [IO.FileAttributes]::ReparsePoint){throw "Linked Pacenote texture: $filename"}
 }
 foreach($type in @('Start','Checkpoint1','Checkpoint2','End','Finish','PitIn','PitOut')){if(!(@($types.Keys) -ccontains $type)){throw "Pacenotes catalog missing timing definition: $type"}}
}
function Get-TreeInventory([string]$Root) {
 $todo=New-Object 'System.Collections.Generic.Stack[string]';$todo.Push($Root)
 while($todo.Count){
  $dir=$todo.Pop()
  foreach($i in Get-ChildItem -LiteralPath $dir -Force){
   if($i.Attributes -band [IO.FileAttributes]::ReparsePoint){throw "Cannot copy linked entry: $($i.FullName)"}
   $rel=$i.FullName.Substring($Root.Length+1)
   if($i.PSIsContainer){$todo.Push($i.FullName);[pscustomobject]@{Relative=$rel;Directory=$true;Hash='';Length=0}}
   else{[pscustomobject]@{Relative=$rel;Directory=$false;Hash=(Get-FileHash -LiteralPath $i.FullName -Algorithm SHA256).Hash;Length=$i.Length}}
  }
 }
}
function Copy-OriginalInstallation([string]$Source,[string]$Destination) {
 Assert-PlainPath $Source;Assert-PlainPath $Destination;Assert-SeparatePaths $Source $Destination
 foreach($n in @('BobsTrackBuilder.exe','BobsBits.dll','BTBXPacker.exe')){if((Get-PEMachine (Join-Path $Source $n)) -ne 0x14c){throw "Original 32-bit BTB required: $n"}}
 if(!(Test-Path -LiteralPath (Join-Path $Source 'XPacks') -PathType Container)){throw 'Original XPacks directory missing.'}
 Assert-PacenoteCatalog $Source
 if(Test-Path -LiteralPath $Destination){if(@(Get-ChildItem -LiteralPath $Destination -Force).Count){throw 'First-time destination must be new or empty.'}}
 Assert-Closed
 Write-Host 'Inventorying original BTB installation; source files will not be modified...'
 $inventory=@(Get-TreeInventory $Source)
 $parent=Split-Path -Parent $Destination
 [IO.Directory]::CreateDirectory($parent)|Out-Null
 $stage=Join-Path $parent ('.GamingFer-migration-'+[Guid]::NewGuid().ToString('N'))
 [IO.Directory]::CreateDirectory($stage)|Out-Null
 try{
  $files=@($inventory|Where-Object {!$_.Directory});$count=0
  foreach($i in $inventory|Where-Object Directory){[IO.Directory]::CreateDirectory((Join-Path $stage $i.Relative))|Out-Null}
  foreach($i in $files){
   $from=Join-Path $Source $i.Relative;$to=Join-Path $stage $i.Relative
   if((Get-Item -LiteralPath $from -Force).Attributes -band [IO.FileAttributes]::ReparsePoint){throw "Source changed during copy: $($i.Relative)"}
   Assert-PlainPath (Split-Path -Parent $from)
   [IO.File]::Copy($from,$to,$false)
   if((Get-FileHash -LiteralPath $to -Algorithm SHA256).Hash -ne $i.Hash){throw "Copied file checksum mismatch: $($i.Relative)"}
   $count++;if($count%100 -eq 0){Write-Host "Copied and verified $count / $($files.Count) files"}
  }
  Assert-Closed
  $after=@(Get-TreeInventory $Source);$actual=@(Get-TreeInventory $stage)
  $expected=@($inventory|ForEach-Object {"$($_.Relative)|$($_.Directory)|$($_.Hash)|$($_.Length)"}|Sort-Object)
  foreach($tree in @(@{Items=$after},@{Items=$actual})){
   $list=@($tree.Items|ForEach-Object {"$($_.Relative)|$($_.Directory)|$($_.Hash)|$($_.Length)"}|Sort-Object)
   if($expected.Count -ne $list.Count -or @(Compare-Object $expected $list -CaseSensitive).Count){throw 'Installation tree changed during copy; no upgrade applied.'}
  }
  Assert-PacenoteCatalog $stage
  Write-Host "Verified complete copy: $count files; $($inventory.Count-$count) directories."
  return $stage
 }catch{Write-Warning "Copy incomplete; staging folder retained for inspection: $stage";throw}
}
function Publish-InstallationCopy([string]$Stage,[string]$Destination,[string]$Source) {
 Assert-SeparatePaths $Source $Destination;Assert-PlainPath $Stage;Assert-Closed
 if(Test-Path -LiteralPath $Destination){[IO.Directory]::Delete($Destination,$false)}
 [IO.Directory]::Move($Stage,$Destination)
}
