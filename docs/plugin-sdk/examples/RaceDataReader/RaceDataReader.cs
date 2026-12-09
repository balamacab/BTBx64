using System.Runtime.CompilerServices;
using GamingFer.BTB.Scene;
namespace GamingFer.SDK.Examples {
 public static class RaceDataReader {
  public static string Summarize(ISceneV1 scene){
   if(scene==null||(scene.GetCapabilities()&(SceneCapabilities)229376)!=(SceneCapabilities)229376)return "Race data unavailable.";
   return Read(scene);
  }
  [MethodImpl(MethodImplOptions.NoInlining)]
  static string Read(ISceneV1 scene){
   var r=scene.Capture(new CaptureOptions{Include=SceneCapabilities.Cameras|SceneCapabilities.StoredWaypoints});
   if(r.Status!=SceneStatus.Ok)return r.Status+": "+r.Message;
   return "Cameras: "+r.Snapshot.Cameras.Length+"; stored waypoints: "+(r.Snapshot.Driveline==null?0:r.Snapshot.Driveline.Waypoints.Length);
  }
 }
}
