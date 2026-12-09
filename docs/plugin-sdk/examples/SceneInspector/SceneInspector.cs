using System;
using System.Reflection;
using System.Windows.Forms;
using GamingFer.BTB.Plugins;
using GamingFer.BTB.Scene;
namespace GamingFer.SDK.Examples {
 public sealed class SceneInspector:IPluginV1 {
  public string Id{get{return "gamingfer.sdk.scene-inspector";}}
  public int ApiVersion{get{return 1;}}
  public void Register(PluginContext c){
   c.AddMenuItem("Tools","Inspect scene snapshot",delegate{
    string text=Inspect(c);
    MessageBox.Show(c.Owner,text,"Scene Inspector",MessageBoxButtons.OK,MessageBoxIcon.Information);
   });
  }
  public static string Inspect(PluginContext c){
   // Probe the documented public member only, so R1-R6 hosts report unsupported.
   MethodInfo m=typeof(PluginContext).GetMethod("TryGetService",new[]{typeof(string),typeof(int),typeof(object).MakeByRefType()});
   if(m==null)return "Scene service is not installed.";
   object[] args={"btb.scene",1,null};
   if(!(bool)m.Invoke(c,args))return "Scene service is unavailable.";
   return Read(args[2]);
  }
  [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
  static string Read(object value){
   ISceneV1 scene=value as ISceneV1;if(scene==null)return "Scene contract unavailable.";
   SceneResult result=scene.Capture(new CaptureOptions{MaxRecords=1000000});
   if(result.Status!=SceneStatus.Ok)return result.Status+": "+result.Message;
   SceneSnapshot s=result.Snapshot;int nodes=0,faces=0,linked=0,selected=0;
   foreach(var road in s.Roads)nodes+=road.Nodes.Length;
   foreach(var area in s.Terrain)foreach(var face in area.Faces){faces++;if(face.HasRoadLink)linked++;if(face.Selected)selected++;}
   return "Project: "+s.ProjectName+"\r\nRoads: "+s.Roads.Length+"\r\nRoad nodes: "+nodes+"\r\nTerrain anchors: "+s.Anchors.Length+"\r\nLogical terrain faces: "+faces+"\r\nSelected faces: "+selected+"\r\nRoad-linked faces: "+linked+"\r\nBackground images: "+s.Backgrounds.Length+"\r\nRead-only snapshot; no changes made.";
  }
 }
}
