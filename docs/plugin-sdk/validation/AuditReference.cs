using System;
using System.Collections.Generic;
using Mono.Cecil;
class Audit {
 static List<string> Surface(ModuleDefinition m){
  var a=new List<string>();
  foreach(var t in m.Types)if(t.IsPublic){
   a.Add("TYPE "+t.FullName+" "+t.IsInterface+" "+t.IsSealed+" "+t.IsAbstract);
   foreach(var x in t.Methods)if(x.IsPublic)a.Add("METHOD "+x.FullName+" "+x.IsStatic);
   foreach(var f in t.Fields)if(f.IsPublic)a.Add("FIELD "+f.FullName+" "+f.Constant);
  }a.Sort(StringComparer.Ordinal);return a;
 }
 static void Need(bool ok,string s){if(!ok)throw new Exception(s);Console.WriteLine("PASS "+s);}
 static void Main(string[] a){
  using(var reference=ModuleDefinition.ReadModule(a[0]))using(var host=ModuleDefinition.ReadModule(a[1])){
   Need(reference.Assembly.Name.FullName==host.Assembly.Name.FullName&&reference.RuntimeVersion==host.RuntimeVersion&&reference.Architecture==host.Architecture,"exact reference identity, CLR metadata and x64 architecture");
   Need(String.Join("\n",Surface(reference).ToArray())==String.Join("\n",Surface(host).ToArray()),"exact public R6 type, method and constant surface");
   for(int i=2;i<a.Length;i++)using(var plugin=ModuleDefinition.ReadModule(a[i])){
    bool seen=false;foreach(var r in plugin.AssemblyReferences){if(r.Name=="GamingFer.BTB.Plugins"){seen=true;Need(r.FullName==host.Assembly.Name.FullName,"plugin references real host identity");}else Need(r.Name=="mscorlib"||r.Name=="System"||r.Name=="System.Windows.Forms"||r.Name=="System.Drawing"||r.Name=="System.Xml","framework dependency only: "+r.Name);}
    Need(seen&&plugin.Architecture==TargetArchitecture.AMD64&&plugin.RuntimeVersion=="v2.0.50727","plugin x64 CLR2 metadata");
   }
  }
 }
}
