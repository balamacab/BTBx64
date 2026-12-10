using System.Runtime.CompilerServices;
using GamingFer.BTB.Scene;
namespace GamingFer.SDK.Examples {
 public static class EditPreflightReader {
  public static string Summarize(ISceneV1 scene,int roadIndex,string proposed){
   try{return Read(scene,roadIndex,proposed);}catch(System.TypeLoadException){return "Edit preflight unavailable.";}
  }
  [MethodImpl(MethodImplOptions.NoInlining)]
  static string Read(ISceneV1 scene,int roadIndex,string proposed){
   var api=scene as IEditPreflightSceneV1;if(api==null)return "Edit preflight unavailable.";
   var t=api.ObserveRoadRenameTarget(roadIndex);
   if(t.Status!=EditPlanStatus.Valid)return t.Status.ToString();
   var r=api.CheckRoadRename(new RoadRenamePlan{Token=t.Token,ProposedName=proposed});
   return r.Status==EditPlanStatus.Valid?(r.WouldChange?"Rename preflight valid; no write":"No change"):r.Status.ToString();
  }
 }
}
