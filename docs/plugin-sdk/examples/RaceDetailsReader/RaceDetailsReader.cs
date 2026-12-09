using System.Runtime.CompilerServices;
using GamingFer.BTB.Scene;
namespace GamingFer.SDK.Examples {
 public static class RaceDetailsReader {
  public static string Summarize(ISceneV1 scene){
   if(scene==null||(scene.GetCapabilities()&(SceneCapabilities)786432)!=(SceneCapabilities)786432)return "Race details unavailable.";
   return Read(scene);
  }
  [MethodImpl(MethodImplOptions.NoInlining)]
  static string Read(ISceneV1 scene){
   var r=scene.Capture(new CaptureOptions{Include=SceneCapabilities.RaceDefinitions|SceneCapabilities.WaypointDetails});
   if(r.Status!=SceneStatus.Ok)return r.Status+": "+r.Message;
   var d=r.Snapshot.Driveline;if(d==null)return "No driveline.";
   return "Gates: "+d.Definitions.Gates.Length+"; corridor records: "+(d.Definitions.CenterlineCorridors.Length+d.Definitions.PitlaneCorridors.Length)+"; waypoint details: "+d.WaypointDetails.Length;
  }
 }
}
