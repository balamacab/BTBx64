using System.Runtime.CompilerServices;
using GamingFer.BTB.Scene;
namespace GamingFer.SDK.Examples {
 public static class SpatialReader {
  public static string Summarize(ISceneV1 scene,Vec3 origin){
   try{return Read(scene,origin);}catch(System.TypeLoadException){return "Spatial queries unavailable.";}
  }
  [MethodImpl(MethodImplOptions.NoInlining)]
  static string Read(ISceneV1 scene,Vec3 origin){
   var query=scene as ISpatialSceneV1;
   if(query==null)return "Spatial queries unavailable.";
   var r=query.Query(new SpatialQueryOptions{Kind=SpatialQueryKind.FreeTerrainDownwardRay,Origin=origin});
   if(r.Status!=SceneStatus.Ok)return r.Status+": "+r.Message;
   return r.Found?"Free terrain hit":"No free terrain hit";
  }
 }
}
