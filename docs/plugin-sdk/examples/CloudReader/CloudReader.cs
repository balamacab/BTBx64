using System.Runtime.CompilerServices;
using GamingFer.BTB.Scene;
namespace GamingFer.SDK.Examples {
 public static class CloudReader {
  public static string Summarize(ISceneV1 scene){
   if(scene==null||(scene.GetCapabilities()&(SceneCapabilities)8192)==0)return "Cloud metadata unavailable.";
   return Read(scene);
  }
  [MethodImpl(MethodImplOptions.NoInlining)]
  static string Read(ISceneV1 scene){
   var r=scene.Capture(new CaptureOptions{Include=SceneCapabilities.PointClouds});
   if(r.Status!=SceneStatus.Ok)return r.Status+": "+r.Message;
   return "Clouds: "+r.Snapshot.Clouds.Length+"; cached points: "+(r.Snapshot.CloudState==null?0:r.Snapshot.CloudState.CachedTotal);
  }
  public static SceneResult ReadPage(ISceneV1 scene,int cloud,long offset){
   if(scene==null||(scene.GetCapabilities()&(SceneCapabilities)16384)==0)return null;
   return Page(scene,cloud,offset);
  }
  [MethodImpl(MethodImplOptions.NoInlining)]
  static SceneResult Page(ISceneV1 scene,int cloud,long offset){
   return scene.Capture(new CaptureOptions{Include=SceneCapabilities.PointCloudPoints,CloudIndex=cloud,CloudOffset=offset,CloudMaxPoints=10000});
  }
 }
}
