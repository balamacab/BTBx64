using System.Runtime.CompilerServices;
using GamingFer.BTB.Scene;
namespace GamingFer.SDK.Examples {
 public static class NativeReadReader {
  public static string Summarize(ISceneV1 scene){
   if(scene==null||(scene.GetCapabilities()&(SceneCapabilities)1879048192)!=(SceneCapabilities)1879048192)return "Native definitions unavailable.";
   return Read(scene);
  }
  [MethodImpl(MethodImplOptions.NoInlining)]
  static string Read(ISceneV1 scene){
   var r=scene.Capture(new CaptureOptions{Include=SceneCapabilities.AssetDefinitions|SceneCapabilities.ProjectSettings|SceneCapabilities.TerrainFaceSettings});
   if(r.Status!=SceneStatus.Ok)return r.Status+": "+r.Message;
   int n=0;foreach(var x in r.Snapshot.XPacks)foreach(var a in x.Assets)if(a.Material!=null)n++;
   return "Materials: "+n+"; terrain areas: "+r.Snapshot.Terrain.Length;
  }
 }
}
