using System.Runtime.CompilerServices;
using GamingFer.BTB.Scene;
namespace GamingFer.SDK.Examples {
 public static class WidthCamberReader {
  public static string Summarize(ISceneV1 scene){
   if(scene==null||(scene.GetCapabilities()&(SceneCapabilities)128)==0)return "Road width/camber unavailable.";
   return Read(scene);
  }
  [MethodImpl(MethodImplOptions.NoInlining)]
  static string Read(ISceneV1 scene){
   var r=scene.Capture(new CaptureOptions{Include=SceneCapabilities.RoadWidthCamber});
   if(r.Status!=SceneStatus.Ok)return r.Status+": "+r.Message;
   int widths=0,cambers=0;
   foreach(var road in r.Snapshot.Roads){widths+=road.Widths.Length;cambers+=road.Cambers.Length;}
   return "Widths: "+widths+"; cambers: "+cambers;
  }
 }
}
