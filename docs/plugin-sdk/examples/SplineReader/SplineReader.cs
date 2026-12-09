using System;
using System.Runtime.CompilerServices;
using GamingFer.BTB.Scene;
namespace GamingFer.SDK.Examples {
 public static class SplineReader {
  public static string Summarize(ISceneV1 scene){
   if(scene==null||(scene.GetCapabilities()&(SceneCapabilities)16)==0)return "Native spline sampling is unavailable.";
   return Read(scene);
  }
  [MethodImpl(MethodImplOptions.NoInlining)]
  static string Read(ISceneV1 scene){
   var r=scene.Capture(new CaptureOptions{Include=SceneCapabilities.RoadSplines,SplineIntervalsPerSegment=8,MaxRecords=100000});
   if(r.Status!=SceneStatus.Ok)return r.Status+": "+r.Message;
   int segments=0,samples=0;
   foreach(var road in r.Snapshot.Roads)foreach(var segment in road.SplineSegments){segments++;samples+=segment.Samples.Length;}
   return "Native spline segments: "+segments+"; samples: "+samples;
  }
 }
}
