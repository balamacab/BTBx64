using System.Runtime.CompilerServices;
using GamingFer.BTB.Scene;
namespace GamingFer.SDK.Examples{
 public static class TextureChartReader{
  public static string Summarize(ISceneV1 scene){
   if(scene==null||(scene.GetCapabilities()&(SceneCapabilities)8388608)==0)return "Sectional charts unavailable.";
   return Read(scene);
  }
  [MethodImpl(MethodImplOptions.NoInlining)]
  static string Read(ISceneV1 scene){
   var r=scene.Capture(new CaptureOptions{Include=SceneCapabilities.SectionalTextureCharts});
   if(r.Status!=SceneStatus.Ok)return r.Status+": "+r.Message;
   int count=0;
   foreach(var o in r.Snapshot.SObjects)if(o.Definition.SectionalScale!=null)count+=o.Definition.SectionalScale.TextureCharts.Length;
   return "Stored sectional charts: "+count;
  }
 }
}
