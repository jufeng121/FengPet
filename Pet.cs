using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

class Motion {
    public double X,Y,V;
    public int Direction=-1;
    public bool Air;
    public void Step(Rectangle area,int size,double dt,bool walk){
        double floor=area.Bottom-size, right=area.Right-size;
        if(Y<floor){
            V=Math.Min(1500,V+dt*size*8);
            Y+=V*dt;
        }
        if(Y>=floor){Y=floor;V=0;}
        Y=Math.Max(area.Top,Y);
        Air=Y<floor;
        if(!Air && walk) X+=Direction*size*.30*dt;
        if(X<=area.Left){X=area.Left;Direction=1;}
        if(X>=right){X=right;Direction=-1;}
    }
}
class Pet : Form {
    [StructLayout(LayoutKind.Sequential,Pack=1)]
    struct Blend {public byte op,flags,alpha,format;}
    [DllImport("user32.dll",SetLastError=true)] static extern bool UpdateLayeredWindow(IntPtr h,IntPtr dest,ref Point p,ref Size size,IntPtr src,ref Point origin,int key,ref Blend b,int flags);
    [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleDC(IntPtr dc);
    [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr dc,IntPtr obj);
    [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr obj);
    [DllImport("gdi32.dll")] static extern bool DeleteDC(IntPtr dc);
    [DllImport("user32.dll")] static extern bool SetProcessDpiAwarenessContext(IntPtr value);
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
    protected override CreateParams CreateParams {
        get{var cp=base.CreateParams; cp.ExStyle|=0x80000|0x80|0x08000000;return cp;}
    }
    protected override bool ShowWithoutActivation { get{return true;} }
    readonly Duck duck=new Duck();
    readonly Motion m=new Motion();
    readonly Stopwatch clock=Stopwatch.StartNew();
    readonly Timer timer=new Timer();
    readonly NotifyIcon tray=new NotifyIcon();
    readonly ContextMenuStrip menu=new ContextMenuStrip();
    readonly Random rng=new Random();
    readonly string file=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"FengPet","pet.ini");
    Point down,anchor;
    bool held,drag,fixedSpot,nap,walking=true,testing;
    int size=156,suit,treats;
    double last,until,next=4,activity;
    string action="";
    double Now {get{return clock.Elapsed.TotalSeconds;}}
    Point Pos {get{return new Point((int)Math.Round(m.X),(int)Math.Round(m.Y));}}
    Rectangle Area {get{return Screen.FromPoint(new Point(Pos.X+size/2,Pos.Y+size/2)).WorkingArea;}}
    void LoadPet(){
        var a=Screen.PrimaryScreen.WorkingArea;
        m.X=a.Right-size-90;m.Y=a.Bottom-size;
        try{
            if(testing||!File.Exists(file))return;
            var v=Array.ConvertAll(File.ReadAllLines(file),int.Parse);
            if(v.Length!=6)return;
            size=v[0]==112||v[0]==212?v[0]:156;
            suit=Math.Max(0,Math.Min(2,v[1]));fixedSpot=v[2]==1;
            treats=Math.Max(0,v[3]);m.X=v[4];m.Y=v[5];
            m.Y=Area.Bottom-size;
        }catch(Exception){/* Keep defaults when an old save is unreadable. */}
    }
    void SavePet(){
        if(testing)return;
        try{
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            File.WriteAllLines(file+".tmp",Array.ConvertAll(new[]{size,suit,fixedSpot?1:0,treats,Pos.X,Pos.Y},n=>n.ToString()));
            if(File.Exists(file))File.Replace(file+".tmp",file,null);
            else File.Move(file+".tmp",file);
        }catch(Exception){tray.Text="FengPet · 设置未能保存";}
    }
    public Pet(bool test){
        testing=test;
        Text="FengPet";FormBorderStyle=FormBorderStyle.None;TopMost=true;
        ShowInTaskbar=false;StartPosition=FormStartPosition.Manual;AutoScaleMode=AutoScaleMode.None;
        LoadPet();m.Step(Area,size,0,false);Bounds=new Rectangle(Pos,new Size(size,size));
        menu.Font=new Font("Microsoft YaHei UI",10);menu.ShowImageMargin=false;
        tray.Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        tray.Text="FengPet · 豆芽  |  右键打开菜单";tray.ContextMenuStrip=menu;
        tray.DoubleClick+=delegate{Toggle();};
        menu.Opening+=delegate{BuildMenu();};BuildMenu();
        timer.Interval=32;timer.Tick+=delegate{TickPet();};
        Shown+=delegate{tray.Visible=!test;TickPet();timer.Start();};
        FormClosed+=delegate{SavePet();timer.Dispose();tray.Visible=false;tray.Dispose();menu.Dispose();};
    }
    void Toggle(){
        if(Visible){Hide();timer.Stop();}
        else{Show();activity=Now;timer.Start();TickPet();}
    }
    void Play(string a){
        if(!Visible)Toggle();
        action=a;activity=Now;until=Now+1.65;nap=false;
        if(a=="eat"){treats++;SavePet();}
    }
    void Item(string label,Action run){
        var i=menu.Items.Add(label);i.Click+=delegate{run();};
    }
    void BuildMenu(){
        while(menu.Items.Count>0)menu.Items[0].Dispose();
        var title=menu.Items.Add("豆芽   ·   已吃 "+treats+" 块饼干");title.ForeColor=Color.Teal;
        menu.Items.Add(new ToolStripSeparator());
        Item("喂块饼干",()=>Play("eat"));
        Item("摸摸头",()=>Play("love"));
        Item(nap||Now-activity>=90?"叫醒豆芽":"睡一觉",()=>{nap=!(nap||Now-activity>=90);activity=Now;until=0;if(!Visible)Toggle();});
        Item(fixedSpot?"恢复散步":"原地陪伴",()=>{fixedSpot=!fixedSpot;activity=Now;nap=false;SavePet();});
        var hats=new ToolStripMenuItem("换装");
        var scales=new ToolStripMenuItem("大小");
        for(int i=0;i<3;i++){
            int k=i,n=new[]{112,156,212}[i];
            var hat=new ToolStripMenuItem(new[]{"薄荷嫩芽","草莓贝雷帽","蓝莓毛线帽"}[i]){Checked=suit==i};
            hat.Click+=delegate{suit=k;Play("love");SavePet();};hats.DropDownItems.Add(hat);
            var scale=new ToolStripMenuItem(new[]{"小","中","大"}[i]){Checked=n==size};
            scale.Click+=delegate{m.X+=(size-n)/2;m.Y+=size-n;size=n;m.Step(Area,size,0,false);Bounds=new Rectangle(Pos,new Size(n,n));SavePet();};
            scales.DropDownItems.Add(scale);
        }
        menu.Items.Add(hats);menu.Items.Add(scales);menu.Items.Add(new ToolStripSeparator());
        Item(Visible?"藏到托盘":"回到桌面",Toggle);
        Item("退出 FengPet",Close);
    }
    protected override void OnMouseDown(MouseEventArgs e){
        if(e.Button==MouseButtons.Right){menu.Show(Cursor.Position);return;}
        if(e.Button!=MouseButtons.Left)return;
        held=Capture=true;down=Cursor.Position;anchor=e.Location;activity=Now;nap=false;until=0;
    }
    protected override void OnMouseMove(MouseEventArgs e){
        if(!held)return;
        Point p=Cursor.Position;
        if(Math.Abs(p.X-down.X)+Math.Abs(p.Y-down.Y)>4)drag=true;
        if(drag){m.X=p.X-anchor.X;m.Y=p.Y-anchor.Y;m.V=0;TickPet();}
    }
    protected override void OnMouseUp(MouseEventArgs e){
        if(!held||e.Button!=MouseButtons.Left)return;
        bool moved=drag;held=drag=Capture=false;activity=Now;
        if(!moved)Play("love");else{walking=false;next=Now+2;SavePet();}
    }
    protected override void OnMouseCaptureChanged(EventArgs e){
        if(!Capture)held=drag=false;
    }
    void TickPet(){
        double t=Now,dt=Math.Min(.06,t-last);last=t;
        if(t>next){walking=!walking;next=t+rng.Next(2,7);if(walking&&rng.Next(2)==0)m.Direction*=-1;}
        bool sleep=nap||t-activity>=90;
        bool walk=walking&&!fixedSpot&&!held&&!sleep&&t>=until&&!menu.Visible;
        if(!held)m.Step(Area,size,dt,walk);
        string mode=drag||m.Air?"air":sleep?"sleep":t<until?action:walk?"walk":"idle";
        timer.Interval=mode=="sleep"?150:mode=="idle"?80:32;
        float gaze=Math.Max(-2,Math.Min(2,(Cursor.Position.X-Pos.X-size/2)/70f));
        using(var bmp=duck.Frame(size,t,mode,suit,m.Direction<0,gaze)){
            IntPtr dc=CreateCompatibleDC(IntPtr.Zero),h=bmp.GetHbitmap(Color.FromArgb(0)),old=SelectObject(dc,h);
            try{
                Point point=Pos,zero=Point.Empty;Size sz=bmp.Size;var blend=new Blend{alpha=255,format=1};
                if(!UpdateLayeredWindow(Handle,IntPtr.Zero,ref point,ref sz,dc,ref zero,0,ref blend,2))
                    throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
            }finally{SelectObject(dc,old);DeleteObject(h);DeleteDC(dc);}
        }
    }
    [STAThread] static int Main(string[] args){
        if(args.Length>0&&args[0]=="--samples"){Duck.Samples();return 0;}
        if(args.Length>0&&args[0]=="--test")return Tests.Run();
        try{SetProcessDpiAwarenessContext(new IntPtr(-4));}catch(EntryPointNotFoundException){SetProcessDPIAware();}
        Application.EnableVisualStyles();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
        bool test=args.Length>0&&args[0]=="--smoke",first;
        using(var mutex=new System.Threading.Mutex(true,test?"FengPet.Test":"FengPet.Desktop",out first)){
            if(!first)return 2;
            using(var p=new Pet(test)){
                if(test)p.Shown+=delegate{
                    p.Play("eat");p.TickPet();p.BuildMenu();
                    if(!p.Visible||p.treats!=1||p.Width!=156)throw new Exception("Window");
                    ((ToolStripMenuItem)p.menu.Items[6]).DropDownItems[1].PerformClick();
                    ((ToolStripMenuItem)p.menu.Items[7]).DropDownItems[2].PerformClick();
                    p.TickPet();
                    if(p.suit!=1||p.Width!=212)throw new Exception("Appearance "+p.suit+" "+p.size+" "+p.Width);
                    p.menu.Show(p.Location);
                    if(!p.menu.Visible)throw new Exception("Menu");
                    p.menu.Close();
                    p.Toggle();
                    if(p.Visible||p.timer.Enabled)throw new Exception("Hide");
                    p.Toggle();
                    if(!p.Visible||!p.timer.Enabled)throw new Exception("Show");
                    p.BeginInvoke(new Action(p.Close));
                };
                try{Application.Run(p);}
                catch(Exception e){
                    if(!test)throw;
                    File.WriteAllText("smoke.log",e.ToString());return 8;
                }
            }
        }
        return 0;
    }
}


