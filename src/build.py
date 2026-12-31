# python -I PaperPocket/installer/build.py <vpk> <out.exe>
import gzip,hashlib,os,struct,subprocess,sys,shutil
D=os.path.dirname(os.path.abspath(__file__));W='D:/DeadlockMods/PaperPocket/build/inst/';os.makedirs(W,exist_ok=True)
vpk,out=sys.argv[1:3];b=open(vpk,'rb').read()
open(W+'info.txt','w',newline='\n').write(hashlib.sha256(b).hexdigest()+'\n'+str(len(b))+'\n')
with open(W+'skin.gz','wb') as f: f.write(gzip.compress(b,9,mtime=0))
for s,d in(('synth_card','art.png'),('synth_mm','mm.png')): shutil.copy(W+f'inst_{s}.png',W+d)
p=open(W+'mm.png','rb').read();w,h=struct.unpack('>II',p[16:24])
open(W+'fox.ico','wb').write(struct.pack('<HHH',0,1,1)+struct.pack('<BBBBHHII',w,h,0,0,1,32,len(p),22)+p)
w=lambda x:x.replace('/','\\')
r=subprocess.run([r'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe','/nologo','/target:winexe','/platform:anycpu','/optimize+','/codepage:65001','/out:'+w(out),'/win32icon:'+w(W+'fox.ico'),
 '/r:System.Windows.Forms.dll','/r:System.Drawing.dll',*[f'/resource:{w(W+f)},{n}' for f,n in(('skin.gz','skin'),('info.txt','info'),('art.png','art'),('fox.ico','icon'))],w(D+'/Installer.cs')],capture_output=True)
print(r.stdout.decode('cp866','replace').encode('ascii','replace').decode(),r.returncode);print(os.path.getsize(out)>>20 if r.returncode==0 else 'FAIL','MB')
