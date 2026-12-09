using System.Runtime.CompilerServices;
using GamingFer.BTB.Scene;
namespace GamingFer.SDK.Examples {
 public static class AssemblyReader {
  public static string Summarize(ISceneV1 scene){
   if(scene==null||(scene.GetCapabilities()&(SceneCapabilities)7340032)!=(SceneCapabilities)7340032)return "Assembly definitions unavailable.";
   return Read(scene);
  }
  [MethodImpl(MethodImplOptions.NoInlining)]
  static string Read(ISceneV1 scene){
   var r=scene.Capture(new CaptureOptions{Include=SceneCapabilities.ObjectGroups|SceneCapabilities.ObjectTemplates|SceneCapabilities.SObjectDefinitions});
   if(r.Status!=SceneStatus.Ok)return r.Status+": "+r.Message;
   return "Groups: "+r.Snapshot.Groups.Length+"; templates: "+r.Snapshot.ObjectTemplates.Length+"; SObjects: "+r.Snapshot.SObjects.Length;
  }
 }
}
