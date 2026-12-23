using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Reflection;
using System.Collections.Generic;
partial class Engine {
 class Ref {public int id,r; public byte[] rgb;}
 List<Ref> db=new List<Ref>(); byte[] p=new byte[960*380*3];
 public Engine(){using(var b=new BinaryReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("features.bin"))){while(b.BaseStream.Position<b.BaseStream.Length){var t=new Ref{id=b.ReadInt32(),r=b.ReadInt32()};t.rgb=b.ReadBytes(12*t.r*t.r);db.Add(t);}}}
 int Match(int x,int y,bool port,out int error){int best=10000000,label=-1;int step=port?2:3;
 foreach(var t in db){int r=t.r;if((r==14)!=port)continue;
 for(int dy=-2;dy<=2;dy++)for(int dx=-2;dx<=2;dx++){
 int s=0;for(int j=1;j<2*r && s<best;j+=step){int k=((y+dy+j-r)*960+x+dx-r)*3;for(int i=1;i<2*r;i+=step){int u=k+i*3,v=(j*2*r+i)*3;
 int a=Math.Abs(p[u+2]-t.rgb[v])+Math.Abs(p[u+1]-t.rgb[v+1])+Math.Abs(p[u]-t.rgb[v+2]);
 if(!port && (i<5||i>54||j<5||j>54))a/=3;
 s+=a;}}
 if(s<best){best=s;label=t.id;}
 }}error=best/(port?588:1200);return label;}
 public string mode,desc,map; public int x,err; public bool valid;
 public string Analyze(Bitmap im,bool portsOnly=false){var d=im.LockBits(new Rectangle(0,0,960,380),ImageLockMode.ReadOnly,PixelFormat.Format24bppRgb);try{Marshal.Copy(d.Scan0,p,0,p.Length);}finally{im.UnlockBits(d);}
 valid=false;x=0;desc="等待物品";mode="等待游戏";map="";int[] slots=new int[3];int e;
 for(int i=0;i<3;i++){slots[i]=Match(823+i*10,i==0?40:i==1?142:239,true,out e);if(e>32||slots[i]/3!=slots[0]/3)return null;}
 if(slots[0]==slots[1]||slots[0]==slots[2]||slots[1]==slots[2])return null;
 valid=true;int m=slots[0]/3;mode=new[]{"颜色","形状","地区"}[m];string[] names={"红色","绿色","白色","方形","星形","圆形","白垩洲","谷地","武陵"};foreach(int s in slots)map+=names[s]+"  ";
 if(portsOnly)return null;
 int end=0,last=0;for(int col=754;col>=385;col--){bool dark=false;for(int row=136;row<198;row++){int q=(row*960+col)*3;if(p[q]<88&&p[q+1]<88&&p[q+2]<88){dark=true;break;}}
 if(dark){if(end==0)end=col;last=col;}else if(end!=0&&last-col>7){int w=end-last;if(w>=46&&w<=67){x=(end+last)/2;break;}end=0;}}
 return Classify(m,slots,names);}
 string Classify(int m,int[] slots,string[] names,int id=-1){
 if(x==0)return null;if(id<0)id=Match(x,167,false,out err);if(err>43){desc="待确认";return null;}
 if(id==10){desc="违禁品";return "Space";}if(id==9){desc="炫彩";return "J";}
 int attr=0;
 if(m!=0){
  int[] cost={int.MaxValue,int.MaxValue,int.MaxValue};
  foreach(var t in db){if(t.id<300)continue;int shape=t.id/100, group=m==1?shape-3:t.id%10;
   int cy=shape==4?28:42;
   for(int dy=-2;dy<=2;dy++)for(int dx=-2;dx<=2;dx++){
    int sum=0;
    for(int j=m==1?4:cy-9;j<=(m==1?56:cy+9);j+=2)for(int i=m==1?2:21;i<=(m==1?58:39);i+=2){
     if(m==1&&i>12&&i<48&&j>13&&j<51)continue;
     int u=((137+j+dy)*960+x+i-30+dx)*3,v=(j*60+i)*3;
     if(m==1){int a=Math.Max(p[u],Math.Max(p[u+1],p[u+2])),b=Math.Max(t.rgb[v],Math.Max(t.rgb[v+1],t.rgb[v+2]));sum+=Math.Abs(Math.Min(140,a)-Math.Min(140,b));}
     else sum+=Math.Abs(p[u+2]-t.rgb[v])+Math.Abs(p[u+1]-t.rgb[v+1])+Math.Abs(p[u]-t.rgb[v+2]);
    }cost[group]=Math.Min(cost[group],sum);
   }
  }
  int pick=Array.IndexOf(cost,Math.Min(cost[0],Math.Min(cost[1],cost[2])));Array.Sort(cost);
  if(cost[1]-cost[0]<300 || (m==2&&cost[0]>13500)){desc="特征不明确";return null;}attr=m*3+pick;
 }
 if(m==0){int red=0,green=0;for(int j=145;j<193;j++)for(int i=x-25;i<=x+25;i++){int u=3*(j*960+i);int b=p[u],g=p[u+1],r=p[u+2];if(r-g>55&&r-b>35&&b>70)red++;if(g-b>65&&g>=r&&g>145)green++;}attr=red>240?0:green>185?1:2;}
 desc=names[attr];return "JKL"[Array.IndexOf(slots,attr)].ToString();}
}
class Gate {
 int prev,hit;string candidate,layout;long then;int stableFrames;
 public bool Ready(int x,string k,long now,string map){
 bool next=x>0&&x<prev-43;
 if(next || (x==0&&now-then>620))hit=0;
 if(map!=layout || map=="" || next){candidate=null;stableFrames=0;layout=map;}
 if(x>0)prev=x;
 bool good=k!=null&&x>=430&&x<=732&&map!="";
 stableFrames=good?(candidate==k?stableFrames+1:1):0;candidate=good?k:null;
 if(x<510||stableFrames<2||hit!=0||now-then<180)return false;hit=x;then=now;return true;}
}
class App:Form {
 [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")]static extern bool GetClientRect(IntPtr w,out Rectangle r);
 [DllImport("user32.dll")]static extern bool ClientToScreen(IntPtr w,ref Point p);
 [DllImport("user32.dll")]static extern bool SetProcessDPIAware();
 [DllImport("user32.dll")]static extern bool RegisterHotKey(IntPtr w,int id,uint mod,uint key);
 [DllImport("user32.dll")]static extern bool UnregisterHotKey(IntPtr w,int id);
 [StructLayout(LayoutKind.Sequential)] struct Key { public ushort vk,scan; public uint flags,time; public UIntPtr extra; }
 [StructLayout(LayoutKind.Sequential)] struct Mouse { public int x,y;public uint data,flags,time;public UIntPtr extra; }
 [StructLayout(LayoutKind.Explicit)] struct Payload { [FieldOffset(0)] public Key key; [FieldOffset(0)] public Mouse mouse; }
 [StructLayout(LayoutKind.Sequential)] struct Input { public uint type;public Payload payload; }
 [DllImport("user32.dll",SetLastError=true)] static extern uint SendInput(uint count,ref Input input,int size);
 [DllImport("user32.dll")] static extern uint MapVirtualKeyW(uint code,uint type);
 [DllImport("user32.dll")] static extern bool SetCursorPos(int x,int y);
 [DllImport("user32.dll")] static extern IntPtr WindowFromPoint(Point pt);
 [DllImport("user32.dll")] static extern IntPtr GetAncestor(IntPtr w,uint flags);
 CheckBox mouseMode=new CheckBox();int sent;string last;
 static void Emit(ref Input input){if(SendInput(1,ref input,Marshal.SizeOf(typeof(Input)))!=1)throw new Exception("系统未接收输入 ("+Marshal.GetLastWin32Error()+")");}
 void Dispatch(string k,Point origin,double scale){
  Input input=new Input();bool click=mouseMode.Checked;
  if(click){int i=k=="Space"?3:"JKL".IndexOf(k[0]);
   Point pos=new Point(origin.X+(int)(new[]{2000,2020,2040,2080}[i]*scale),origin.Y+(int)(new[]{526,732,925,1135}[i]*scale));
   if(!SetCursorPos(pos.X,pos.Y)||Cursor.Position!=pos||GetAncestor(WindowFromPoint(pos),2)!=target)throw new Exception("收货口被遮挡或鼠标受限");
   input.payload.mouse.flags=2;
  }else{input.type=1;ushort vk=(ushort)(k=="Space"?32:k[0]);input.payload.key.vk=vk;input.payload.key.scan=(ushort)MapVirtualKeyW(vk,0);}
  if(GetForegroundWindow()!=target)throw new Exception("前台窗口已变化");
  Emit(ref input);if(click)input.payload.mouse.flags=4;else input.payload.key.flags=2;pending=input;releaseAt=clock.ElapsedMilliseconds+50;
 }
 Engine engine=new Engine();Gate gate=new Gate(); IntPtr target;Timer timer=new Timer{Interval=15};Label state=new Label(),info=new Label(); CheckBox dry=new CheckBox();int count,miss; DateTime start;bool running;
 Input? pending;long releaseAt;readonly System.Diagnostics.Stopwatch clock=System.Diagnostics.Stopwatch.StartNew();
 void Release(){if(!pending.HasValue)return;Input up=pending.Value;Emit(ref up);pending=null;}
 void Cleanup(){try{Release();}catch(Exception ex){info.Text=ex.Message;}if(journal!=null){try{journal.Dispose();}catch(IOException){}journal=null;}}
 StreamWriter journal;long flushAt;long missedAt=-1;
 string previousMap;
 public App(){Text="礼盒分拣助手  ·  v1.6 切换保护版";Font=new Font("Microsoft YaHei UI",10);ClientSize=new Size(425,310);BackColor=Color.FromArgb(246,248,251);FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;
  bool elevated;
  using(var identity=System.Security.Principal.WindowsIdentity.GetCurrent()){
   elevated=new System.Security.Principal.WindowsPrincipal(identity).IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator);
  }
  var status=new Label {Text=elevated?"管理员模式已启用  ·  F4 启停 / F9 停止":"请右键选择「以管理员身份运行」，否则可能无法分拣",TextAlign=ContentAlignment.MiddleCenter,BackColor=elevated?Color.FromArgb(220,246,239):Color.FromArgb(255,239,204),ForeColor=elevated?Color.FromArgb(12,95,80):Color.FromArgb(131,65,0),Dock=DockStyle.Bottom,Height=48};
  Controls.Add(status);
 state.SetBounds(22,16,383,36);state.Font=new Font(Font.FontFamily,14,FontStyle.Bold);state.ForeColor=Color.Teal;state.Text="就绪  /  F4 启动";info.SetBounds(22,62,390,74);info.Text="先进入游戏对局，再在游戏窗口按 F4。\n仅支持前台 16:9 画面，切换窗口自动停止。\nF4 暂停或继续    ·    F9 停止";
 dry.SetBounds(22,145,150,30);dry.Text="只识别，不操作";mouseMode.SetBounds(177,145,235,30);mouseMode.Text="鼠标点击（移动指针）";Controls.Add(mouseMode);dry.CheckedChanged+=delegate{mouseMode.Enabled=!dry.Checked&&!running;};
 var run=new Button{Text="3 秒后启动",BackColor=Color.Teal,ForeColor=Color.White,FlatStyle=FlatStyle.Flat};run.SetBounds(22,194,182,48);var stop=new Button{Text="停止  F9"};stop.SetBounds(218,194,182,48);Controls.AddRange(new Control[]{state,info,dry,run,stop});
 run.Click+=delegate{Stop("请切回游戏…");start=DateTime.Now.AddSeconds(3);timer.Start();};stop.Click+=delegate{Stop("已停止");};timer.Tick+=Tick;
 Shown+=delegate{if(!RegisterHotKey(Handle,9,16384,120)||!RegisterHotKey(Handle,8,16384,115)){MessageBox.Show("F4 或 F9 被占用，请关闭冲突程序后重试。");Close();}};FormClosed+=delegate{timer.Stop();Cleanup();UnregisterHotKey(Handle,8);UnregisterHotKey(Handle,9);};}
 void Stop(string msg){running=false;timer.Stop();Cleanup();dry.Enabled=true;mouseMode.Enabled=!dry.Checked;state.Text=msg;}
 void Begin(){target=GetForegroundWindow();if(target==Handle||target==IntPtr.Zero){Stop("请在游戏窗口按 F4");return;}running=true;dry.Enabled=mouseMode.Enabled=false;sent=0;last="—";engine=new Engine();count=0;missedAt=-1;previousMap=null;try{journal=new StreamWriter(Path.Combine(Application.StartupPath,"sorter7.csv"),true,System.Text.Encoding.UTF8);}catch(IOException){}catch(UnauthorizedAccessException){}timer.Start();}
 protected override void WndProc(ref Message msg){if(msg.Msg==786){if(msg.WParam.ToInt32()==9||running)Stop("已停止");else Begin();}base.WndProc(ref msg);}
 void Tick(object sender,EventArgs ev){try{if(pending.HasValue&&clock.ElapsedMilliseconds>=releaseAt)Release();if(!running){if(DateTime.Now>=start)Begin();return;}
 Rectangle r;Point pt=Point.Empty;if(GetForegroundWindow()!=target||!GetClientRect(target,out r)||!ClientToScreen(target,ref pt)){Stop("已切换窗口，停止");return;}
 if(r.Width<960||Math.Abs(r.Width-r.Height*16/9)>8){Stop("请使用 16:9 游戏画面");return;}
 double f=r.Width/2560.0;string k;
 using(var raw=new Bitmap((int)(1920*f),(int)(760*f)))using(var im=new Bitmap(960,380,PixelFormat.Format24bppRgb)){
 using(var g=Graphics.FromImage(raw))g.CopyFromScreen(pt.X+(int)(320*f),pt.Y+(int)(440*f),0,0,raw.Size);
 using(var g=Graphics.FromImage(im))g.DrawImage(raw,0,0,960,380);k=engine.Step(im,clock.ElapsedMilliseconds);}
 if(!engine.valid){if(missedAt<0)missedAt=clock.ElapsedMilliseconds;if(clock.ElapsedMilliseconds-missedAt>2700){Stop("未识别到对局，已停止");return;}}else missedAt=-1;
 bool fire=engine.fired&&GetForegroundWindow()==target;
 if(journal!=null&&(fire||engine.map!=previousMap||engine.x>=430)){try{journal.WriteLine(DateTime.Now.ToString("HH:mm:ss.fff")+","+engine.mode+","+engine.map+","+engine.x+","+engine.desc+","+k+","+(fire?(dry.Checked?"preview":"trigger"):"wait")+","+engine.currentId+","+engine.queued+","+engine.readyCount);if(clock.ElapsedMilliseconds>=flushAt){journal.Flush();flushAt=clock.ElapsedMilliseconds+1000;}}catch(IOException){}previousMap=engine.map;}
 if(fire){Release();count++;last=k;if(!dry.Checked){Dispatch(k,pt,f);sent++;}}
 state.Text=(dry.Checked?"预览  ·  ":mouseMode.Checked?"鼠标  ·  ":"键盘  ·  ")+engine.mode;info.Text="J / K / L     "+engine.map+"\n"+engine.desc+"    "+k+"    预识别 "+engine.readyCount+"/"+engine.queued+"   上次："+last+"\n触发  "+count+"    系统已接收  "+sent+"    F9 停止";
 }catch(Exception ex){Stop("已停止");info.Text=ex.Message+"\n触发  "+count+"    系统已接收  "+sent;}}
 [STAThread]static void Main(string[] args){if(args.Length>0&&args[0]=="--test"){var en=new Engine();int n=0,valid=0;using(var log=new StreamWriter("replay5.csv",false,System.Text.Encoding.UTF8)){var files=Directory.GetFiles("liveframes","*.jpg");Array.Sort(files);foreach(var path in files){n++;using(var im=new Bitmap(path)){string k=en.Step(im,n*1000/24);if(en.valid)valid++;if(en.fired)log.WriteLine(n+","+en.mode+","+en.map+","+en.desc+","+k+","+en.x+","+en.currentId+","+en.readyCount);}}log.WriteLine("frames="+n+", valid="+valid);}return;}
 SetProcessDPIAware();Application.EnableVisualStyles();Application.Run(new App());}
}
