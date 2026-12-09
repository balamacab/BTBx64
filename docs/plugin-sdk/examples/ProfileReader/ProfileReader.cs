using System.Runtime.CompilerServices;
using GamingFer.BTB.Scene;
namespace GamingFer.SDK.Examples {
 public static class ProfileReader {
  public static string Summarize(ISceneV1 scene){
   if(scene==null||(scene.GetCapabilities()&(SceneCapabilities)64)==0)return "Road profiles unavailable.";
   return Read(scene);
  }
  [MethodImpl(MethodImplOptions.NoInlining)]
  static string Read(ISceneV1 scene){
   var r=scene.Capture(new CaptureOptions{Include=SceneCapabilities.RoadProfiles});
   if(r.Status!=SceneStatus.Ok)return r.Status+": "+r.Message;
   int profiles=0,points=0,spans=0;
   foreach(var road in r.Snapshot.Roads)foreach(var p in road.Profiles){profiles++;points+=p.Points.Length;spans+=p.MaterialSpans.Length;}
   return "Profiles: "+profiles+"; points: "+points+"; material spans: "+spans;
  }
 }
}
