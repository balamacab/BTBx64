using System.Runtime.CompilerServices;
using GamingFer.BTB.Scene;
namespace GamingFer.SDK.Examples {
 public static class ControlPointReader {
  public static string Summarize(ISceneV1 scene){
   if(scene==null||(scene.GetCapabilities()&(SceneCapabilities)32)==0)return "Road control points unavailable.";
   return Read(scene);
  }
  [MethodImpl(MethodImplOptions.NoInlining)]
  static string Read(ISceneV1 scene){
   var r=scene.Capture(new CaptureOptions{Include=SceneCapabilities.RoadControlPoints});
   if(r.Status!=SceneStatus.Ok)return r.Status+": "+r.Message;
   int roads=0,nodes=0;
   foreach(var road in r.Snapshot.Roads)if(road.LineMode==RoadLineMode.Bezier){
    roads++;foreach(var node in road.Nodes)if(node.BezierControls!=null)nodes++;
   }
   return "Bezier roads: "+roads+"; control pairs: "+nodes;
  }
 }
}
