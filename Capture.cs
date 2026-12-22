using System;
using System.Drawing;
using System.Diagnostics;
using System.Threading;
using System.Runtime.InteropServices;
using P=System.IntPtr;
class Desktop:IDisposable {
 [DllImport("user32")] static extern P GetDC(P wnd);
 [DllImport("user32")] static extern int ReleaseDC(P wnd,P dc);
 [DllImport("gdi32")] static extern P CreateCompatibleDC(P dc);
 [DllImport("gdi32")] static extern P CreateDIBSection(P dc,int[] header,int usage,out P data,P section,int offset);
 [DllImport("gdi32")] static extern P SelectObject(P dc,P obj);
 [DllImport("gdi32")] static extern bool DeleteDC(P dc);
 [DllImport("gdi32")] static extern bool DeleteObject(P obj);
 [DllImport("gdi32")] static extern bool BitBlt(P dest,int x,int y,int w,int h,P src,int sx,int sy,uint mode);
 [DllImport("gdi32")] static extern bool GdiFlush();
 [StructLayout(LayoutKind.Sequential)]struct CI{public int size,flags;public P cursor;public Point pt;}
 [StructLayout(LayoutKind.Sequential)]struct II{public int icon,x,y;public P mask,color;}
 [DllImport("user32")] static extern bool GetCursorInfo(ref CI ci);
 [DllImport("user32")] static extern bool GetIconInfo(P icon,out II ii);
 [DllImport("user32")] static extern bool DrawIconEx(P dc,int x,int y,P icon,int w,int h,int step,P brush,int flags);
 P screen,dc,bmp,old,data;Rectangle r;
 public void Open(Rectangle area){
 r=area;screen=GetDC(P.Zero);dc=CreateCompatibleDC(screen);
 int[] hdr=new int[12];hdr[0]=40;hdr[1]=r.Width;hdr[2]=r.Height;hdr[3]=1+(32<<16);
 bmp=CreateDIBSection(dc,hdr,0,out data,P.Zero,0);
 old=SelectObject(dc,bmp);if(old==P.Zero||data==P.Zero||screen==P.Zero)throw new Exception("无法初始化屏幕，请缩小区域。");
 }
 public P Grab(bool cursor){
 if(!BitBlt(dc,0,0,r.Width,r.Height,screen,r.X,r.Y,0x40cc0020))throw new Exception("无法读取桌面，请检查屏幕是否锁定。");
 if(cursor){
 CI ci=new CI();ci.size=Marshal.SizeOf(ci);II ii;
 if(GetCursorInfo(ref ci)&&ci.flags==1&&GetIconInfo(ci.cursor,out ii)){
 DrawIconEx(dc,ci.pt.X-r.X-ii.x,ci.pt.Y-r.Y-ii.y,ci.cursor,0,0,0,P.Zero,3);
 if(ii.mask!=P.Zero)DeleteObject(ii.mask);if(ii.color!=P.Zero)DeleteObject(ii.color);
 }}
 GdiFlush();return data;
 }
 public void Dispose(){if(old!=P.Zero)SelectObject(dc,old);if(bmp!=P.Zero)DeleteObject(bmp);if(dc!=P.Zero)DeleteDC(dc);if(screen!=P.Zero)ReleaseDC(P.Zero,screen);}
}
class Session {
 public volatile bool stop,pause,ready;
 public bool system,mic,cursor,hw;
 public Rectangle area; public string path;public int fps;
 public Stopwatch clock=new Stopwatch();
 public int frames;
 public void Run(){
 using(var movie=new Movie())using(var desk=new Desktop())using(var loop=new Sound())using(var voice=new Sound()){
 desk.Open(area);
 try{if(system)loop.Open(false);}catch(Exception e){throw new Exception("无法使用系统声音，请检查默认播放设备或关闭系统声音。\n"+e.Message);}
 try{if(mic)voice.Open(true);}catch(Exception e){throw new Exception("无法使用麦克风，请检查权限和默认设备或关闭麦克风。\n"+e.Message);}
 movie.Open(path,area.Width,area.Height,fps,mic||system,hw);
 long step=10000000/fps,next=0,samples=0;short[] buf=new short[9600];
 if(system)loop.Pump(true);if(mic)voice.Pump(true);
 clock.Start();ready=true;
 while(!stop||frames==0){
 if(pause&&frames>0){clock.Stop();if(system)loop.Pump(true);if(mic)voice.Pump(true);Thread.Sleep(25);continue;}
 if(!clock.IsRunning){if(system)loop.Pump(true);if(mic)voice.Pump(true);clock.Start();}
 long t=clock.Elapsed.Ticks;
 if(t<next){Thread.Sleep((int)Math.Max(1,(next-t)/10000));continue;}
 if(frames==0)t=0;
 next+=step;if(next<=t)next=t+step;
 movie.Send(desk.Grab(cursor),null,area.Width*area.Height*4,t,step);frames++;
 if(system||mic){
 if(system)loop.Pump(false);if(mic)voice.Pump(false);
 long target=t*48/10000;
 while(samples<target){
 int count=(int)Math.Min(4800,target-samples);
 for(int i=0;i<count*2;i++){
 float v=(system?loop.Next():0)+(mic?voice.Next():0);
 buf[i]=(short)Math.Max(-32768,Math.Min(32767,v*32767));}
 movie.Send(P.Zero,buf,count*4,samples*10000/48,(samples+count)*10000/48-samples*10000/48);samples+=count;
 }}
 }
 clock.Stop();
 }}
}
