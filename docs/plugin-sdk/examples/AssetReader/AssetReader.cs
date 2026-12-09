using System.Runtime.CompilerServices;
using GamingFer.BTB.Scene;
namespace GamingFer.SDK.Examples {
 public static class AssetReader {
  public static string Summarize(ISceneV1 scene){
   if(scene==null||(scene.GetCapabilities()&(SceneCapabilities)4096)==0)return "Asset entries unavailable.";
   return Read(scene);
  }
  [MethodImpl(MethodImplOptions.NoInlining)]
  static string Read(ISceneV1 scene){
   var r=scene.Capture(new CaptureOptions{Include=SceneCapabilities.XPackAssets});
   if(r.Status!=SceneStatus.Ok)return r.Status+": "+r.Message;
   int entries=0;foreach(var p in r.Snapshot.XPacks)entries+=p.Assets.Length;
   return "XPacks: "+r.Snapshot.XPacks.Length+"; asset entries: "+entries;
  }
 }
}
