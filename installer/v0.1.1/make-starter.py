from pathlib import Path
import zipfile,io,json,subprocess,sys,xml.etree.ElementTree as E
from PIL import Image
root=Path.cwd()
gpu=Path('/home/user/projects/gamingfer/ibl-texture-tools/gpu-backend-v0.2.1/production.py')
work=root/'starter-images';work.mkdir(exist_ok=True)
spec=[('Road/Tarmac/tarmac001','Tarmac',(65,67,69),1,'tarmac'),('Wall/Cement/cement001','Concrete',(145,143,138),2,'concrete'),('Ground/Grass/grass001','Grass',(74,95,54),4,'grass')]
jobs=[]
for path,name,rgb,vis,surf in spec:
 f=work/(name+'.png');Image.new('RGB',(128,128),rgb).save(f)
 jobs.append(dict(input=str(f),output=str(work/(name+'.dds')),backend='cuda',format='bc1',color_space='srgb',mip_filter='box'))
j=work/'job.json';j.write_text(json.dumps(jobs))
result=json.loads(subprocess.check_output([sys.executable,str(gpu),str(j)],text=True))
assert all(x['backend']=='cuda-sm50' for x in result)
print(result)
assets={}
for path,name,rgb,vis,surf in spec:
 m=E.Element('material')
 for k,v in [('Description',name+' (starter)'),('PerMeterCoverage','1'),('SpecularPower','16'),('rFactorMaterialName',surf),('VisibilityType',str(vis)),('ShaderType','Diffuse'),('TransparencyType','None')]:E.SubElement(m,k).text=v
 E.SubElement(m,'SpecularColor',R='0',G='0',B='0');E.SubElement(m,'TransparencyChromaColor',R='0',G='0',B='0')
 dm=E.SubElement(m,'DiffMap');E.SubElement(dm,'Path').text=name+'.dds'
 tc=E.SubElement(dm,'texture_coordinate')
 for k,v in [('FlippedHorizontal','1'),('FlippedVertical','1'),('Angle','0')]:E.SubElement(tc,k).text=v
 E.SubElement(tc,'scale',x='1',y='1');E.SubElement(tc,'offset',x='0',y='0');E.SubElement(dm,'MIPBias').text='0'
 assets['Materials/'+path+'.xml']=E.tostring(m,encoding='utf-8',xml_declaration=True)
 assets['Textures/'+name+'.dds']=(work/(name+'.dds')).read_bytes()
 b=io.BytesIO();Image.new('RGB',(128,128),rgb).save(b,format='JPEG',quality=90)
 assets['Materials/'+path+'.jpg']=b.getvalue()
for f in (root/'starter/CrossSections').rglob('*.xml'):
 assets['CrossSections/'+f.relative_to(root/'starter/CrossSections').as_posix()]=f.read_bytes()
 # matching cross-section thumbnails, simple representation
 name='Tarmac' if 'Road' in f.parts else 'Concrete'
 b=io.BytesIO();Image.open(work/(name+'.png')).save(b,format='JPEG',quality=90);assets['CrossSections/'+f.relative_to(root/'starter/CrossSections').with_suffix('.jpg').as_posix()]=b.getvalue()
d=root/'payload/XPacks';d.mkdir(exist_ok=True)
for pack in ['Default','Common']:
 with zipfile.ZipFile(d/(pack+'.zip'),'w',zipfile.ZIP_DEFLATED) as z:
  z.writestr('Description.xml','<?xml version="1.0" encoding="utf-8"?><XPack><Author>GamingFer</Author><Date>2026-12-09</Date><Description>GamingFer minimal starter resources (not original commercial artwork)</Description></XPack>')
  if pack=='Default':
   for k,v in assets.items():z.writestr(k,v)
  else:
   z.writestr('Materials/base.xml',assets['Materials/Ground/Grass/grass001.xml'])
   z.writestr('Textures/Grass.dds',assets['Textures/Grass.dds'])
   z.writestr('Materials/base.jpg',assets['Materials/Ground/Grass/grass001.jpg'])
