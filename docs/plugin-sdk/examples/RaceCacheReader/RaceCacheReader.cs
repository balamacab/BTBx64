using System.Runtime.CompilerServices;
using GamingFer.BTB.Scene;
namespace GamingFer.SDK.Examples{
 public static class RaceCacheReader{
  public static string Summarize(ISceneV1 scene){
   if(scene==null||(scene.GetCapabilities()&(SceneCapabilities)201326592)!=(SceneCapabilities)201326592)return "Race caches unavailable.";
   return Read(scene);
  }
  [MethodImpl(MethodImplOptions.NoInlining)]
  static string Read(ISceneV1 scene){
   var r=scene.Capture(new CaptureOptions{Include=SceneCapabilities.RaceTransforms|SceneCapabilities.Pacenotes});
   if(r.Status!=SceneStatus.Ok)return r.Status+": "+r.Message;
   var d=r.Snapshot.Driveline;if(d==null)return "No driveline.";
   return "Pacenotes: "+d.Pacenotes.Length+"; cached waypoints: "+d.Waypoints.Length;
  }
 }
}
