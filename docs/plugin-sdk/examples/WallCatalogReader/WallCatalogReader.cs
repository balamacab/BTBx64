using System.Runtime.CompilerServices;
using GamingFer.BTB.Scene;
namespace GamingFer.SDK.Examples {
 public static class WallCatalogReader {
  public static string Summarize(ISceneV1 scene){
   if(scene==null||(scene.GetCapabilities()&(SceneCapabilities)3072)!=(SceneCapabilities)3072)return "Wall/catalog snapshots unavailable.";
   return Read(scene);
  }
  [MethodImpl(MethodImplOptions.NoInlining)]
  static string Read(ISceneV1 scene){
   var r=scene.Capture(new CaptureOptions{Include=SceneCapabilities.Walls|SceneCapabilities.XPackCatalog});
   if(r.Status!=SceneStatus.Ok)return r.Status+": "+r.Message;
   int nodes=0;foreach(var w in r.Snapshot.Walls)nodes+=w.Nodes.Length;
   return "Walls: "+r.Snapshot.Walls.Length+"; path nodes: "+nodes+"; XPacks: "+r.Snapshot.XPacks.Length;
  }
 }
}
