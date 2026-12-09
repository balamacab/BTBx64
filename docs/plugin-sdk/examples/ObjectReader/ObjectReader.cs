using System.Runtime.CompilerServices;
using GamingFer.BTB.Scene;
namespace GamingFer.SDK.Examples {
 public static class ObjectReader {
  public static string Summarize(ISceneV1 scene){
   if(scene==null||(scene.GetCapabilities()&(SceneCapabilities)768)!=(SceneCapabilities)768)return "Object snapshots unavailable.";
   return Read(scene);
  }
  [MethodImpl(MethodImplOptions.NoInlining)]
  static string Read(ISceneV1 scene){
   var r=scene.Capture(new CaptureOptions{Include=SceneCapabilities.Objects|SceneCapabilities.SObjects});
   if(r.Status!=SceneStatus.Ok)return r.Status+": "+r.Message;
   int nodes=0;foreach(var o in r.Snapshot.SObjects)nodes+=o.Nodes.Length;
   return "Objects: "+r.Snapshot.Objects.Length+"; SObjects: "+r.Snapshot.SObjects.Length+"; path nodes: "+nodes;
  }
 }
}
