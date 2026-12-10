using System.Runtime.CompilerServices;
using GamingFer.BTB.Scene;
namespace GamingFer.SDK.Examples{
 public static class CacheReader{
  public static string Summarize(ISceneV1 scene){
   if(scene==null||(scene.GetCapabilities()&(SceneCapabilities)50331648)!=(SceneCapabilities)50331648)return "Object caches unavailable.";
   return Read(scene);
  }
  [MethodImpl(MethodImplOptions.NoInlining)]
  static string Read(ISceneV1 scene){
   var r=scene.Capture(new CaptureOptions{Include=SceneCapabilities.ObjectHierarchyCache|SceneCapabilities.SObjectMeshCache});
   if(r.Status!=SceneStatus.Ok)return r.Status+": "+r.Message;
   int children=0,summaries=0;
   foreach(var o in r.Snapshot.Objects)children+=o.HierarchyCache.Children.Length;
   foreach(var o in r.Snapshot.SObjects)summaries+=o.MeshCache.Summaries.Length;
   return "Root children: "+children+"; cached summaries: "+summaries;
  }
 }
}
