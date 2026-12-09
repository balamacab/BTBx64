using System;using System.IO;using System.Reflection;using System.Xml;using BobsBits;using Microsoft.DirectX;
class Starter{
 static void Write(string root,string file,string mat,bool road){
  var c=new CrossSection(road?3:2);
  c.Name=road?"Tarmac starter":"Concrete starter";c.Path="Default\\CrossSections\\"+file.Replace('/','\\');c.ForRoad=road;
  c.SurfaceShape=new SurfaceShape(road?3:2);
  if(road){c.SurfaceShape.Points[0].Pos=new Vector4(-.5f,0,0,0);c.SurfaceShape.Points[1].Pos=new Vector4(0,0,0,0);c.SurfaceShape.Points[2].Pos=new Vector4(.5f,0,0,0);}
  else {c.SurfaceShape.Points[0].Pos=new Vector4(0,0,0,0);c.SurfaceShape.Points[1].Pos=new Vector4(0,1,0,0);}
  c.SurfaceMaterials=new SurfaceMaterials();var m=new SurfaceMaterial();m.StartPoint=0;m.EndPoint=c.SurfaceShape.Points.Length-1;m.Material=new BobsMaterial{Path=mat};m.MaterialPath=mat;m.PerMeterCoverage=1;c.SurfaceMaterials.Add(m);
  string p=Path.Combine(root,file+".xml");Directory.CreateDirectory(Path.GetDirectoryName(p));
  using(var w=new XmlTextWriter(p,System.Text.Encoding.UTF8)){w.Formatting=Formatting.Indented;w.WriteStartDocument();typeof(CrossSection).GetMethod("a",BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public,null,new[]{typeof(XmlTextWriter)},null).Invoke(c,new object[]{w});w.WriteEndDocument();}
 }
 static void Main(string[] a){Write(a[0],"Road/Tarmac/tarmac001","Default\\Materials\\Road\\Tarmac\\tarmac001",true);Write(a[0],"Wall/Cement/cement001","Default\\Materials\\Wall\\Cement\\cement001",false);}
}
