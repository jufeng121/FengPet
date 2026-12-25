using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

class Duck {
    Graphics g;
    const string Ink="#59352B", Gold="#FFCE43", Light="#FFE772", Orange="#FF8938";
    static Color C(string c){return ColorTranslator.FromHtml(c);}
    void Shape(GraphicsPath p,string fill,float line=0,string edge=Ink){
        using(p){
            if(fill!=null) using(var b=new SolidBrush(C(fill))) g.FillPath(b,p);
            if(line>0) using(var pen=new Pen(C(edge),line)){
                pen.LineJoin=LineJoin.Round; pen.StartCap=pen.EndCap=LineCap.Round;
                g.DrawPath(pen,p);
            }
        }
    }
    void Oval(float x,float y,float w,float h,string c,float s=0){
        var p=new GraphicsPath(); p.AddEllipse(x,y,w,h); Shape(p,c,s);
    }
    void Curve(string c,float s,params float[] a){
        var p=new GraphicsPath();
        for(int i=0;i+7<a.Length;i+=6)p.AddBezier(a[i],a[i+1],a[i+2],a[i+3],a[i+4],a[i+5],a[i+6],a[i+7]);
        if(c!=null)p.CloseFigure();Shape(p,c,s);
    }
    void Stroke(string c,float w,params float[] a){
        var p=new GraphicsPath();p.AddBezier(a[0],a[1],a[2],a[3],a[4],a[5],a[6],a[7]); Shape(p,null,w,c);
    }
    void Text(string s,float x,float y,float size){
        using(var f=new Font("Arial",size,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var b=new SolidBrush(C(Ink)))g.DrawString(s,f,b,x,y);
    }
    public Bitmap Frame(int width,double time,string mode,int outfit,bool left,float look){
        var bmp=new Bitmap(width,width,PixelFormat.Format32bppPArgb);
        using(g=Graphics.FromImage(bmp)){
            g.SmoothingMode=SmoothingMode.AntiAlias;
            g.ScaleTransform(width/180f,width/180f);
            bool sleep=mode=="sleep", walk=mode=="walk", air=mode=="air", happy=mode=="love", eat=mode=="eat";
            float wave=(float)Math.Sin(time*3), step=(float)Math.Sin(time*11);
            float bob=walk?-Math.Abs(step)*5:sleep?1.8f*wave:wave;
            if(!air)using(var b=new SolidBrush(Color.FromArgb(44,67,43,28)))g.FillEllipse(b,34,164,111,12);
            var start=g.Save();
            if(left){g.TranslateTransform(180,0);g.ScaleTransform(-1,1);look=-look;}
            if(!sleep)for(int i=-1;i<=1;i+=2){
                float dx=walk?i*step*10:0;
                Oval(79+i*21+dx,157+(walk?Math.Min(0,i*(float)Math.Cos(time*11)*7):air?3:0),28,14,Orange,3.5f);
            }
            g.TranslateTransform(0,bob+(sleep?9:0));
            if(air){g.TranslateTransform(90,98);g.RotateTransform(7*wave);g.TranslateTransform(-90,-98);}
            Curve(Gold,4, 57,106, 35,124,26,109,20,113, 14,118,26,138,36,142, 50,171,124,175,135,144, 144,108,101,88,57,106);
            Oval(71,122,57,36,"#FFF2AE");
            string scarf=outfit==1?"#FC6C62":outfit==2?"#7396EE":"#2CB59B";
            Curve(scarf,3, 62,104,52,113,36,106+step*3,28,99+step*3, 30,120,46,130,64,119, 67,117,68,110,62,104);
            Curve(scarf,3.6f, 52,103,69,96,120,100,128,107, 146,135,44,131,50,112, 50,108,51,106,52,103);
            Oval(103,118,6,6,"#FFF6CB");
            var wing=g.Save();g.TranslateTransform(76,131);g.RotateTransform(air?65+step*35:happy?34+step*26:walk?step*16:wave*4);
            Curve(Light,3.5f, 0,0,-6,-13,-24,-7,-33,-3, -48,0,-27,21,-8,15, 0,13,5,5,0,0);
            g.Restore(wing);
            var head=g.Save();g.TranslateTransform(0,sleep?15:eat?6+step*6:bob*.45f);
            Curve(Light,4, 80,36,57,37,42,54,42,74, 27,105,62,117,99,115, 134,115,158,102,146,75, 145,50,123,34,98,35, 102,25,88,23,82,33, 68,20,61,31,80,36);
            Curve("#FFF5C1",0,48,87,63,73,77,89,99,86, 123,83,133,71,146,87, 154,119,44,124,48,87);
            Stroke("#FFF6AF",5,57,61,59,55,65,50,71,48);
            Oval(58,87,18,9,"#FFAD82");Oval(130,85,14,9,"#FFAD82");
            foreach(float x in new float[]{80,128}){
                if(sleep || happy || time%4.7<.14)Stroke(Ink,4,x-6,80,x-4,sleep?87:73,x+4,sleep?87:73,x+6,80);
                else{Oval(x-5+look,71,11,15,Ink);Oval(x-3+look,73,4,5,"#FFFFFF");}
            }
            if(eat||happy)Oval(98,89,19,12+step*3,"#E96B55",3);
            Curve(Orange,3, 90,89,94,86,96,82,105,82, 115,82,117,87,121,88, 129,96,87,99,90,89);
            if(outfit==0){
                Stroke(Ink,3,93,35,96,28,97,23,99,18);
                Curve("#82CF6A",3,97,25,80,26,76,14,76,11, 90,9,96,16,97,25);
                Curve("#50BC80",3,97,24,98,9,111,6,119,8, 116,20,110,25,97,24);
            }else if(outfit==1){
                Curve("#F9675D",3.5f,57,42,47,16,116,1,127,33, 137,41,64,50,57,42);
                Oval(82,12,13,7,"#F9675D",3);
            }else{
                Oval(93,8,17,17,"#FFF6E1",3);
                Curve(scarf,3, 62,39,67,8,121,11,128,40, 108,46,86,43,62,39);
                Oval(57,33,76,14,"#B9D7FF",3);
            }
            g.Restore(head);
            if(happy)Curve("#FC635F",2, 148,42+wave*4,115,23,143,11,148,24, 158,10,173,28,148,42+wave*4);
            if(eat){Oval(111,101+step*5,23,22,"#FFB35B",3);Oval(116,106+step*5,5,5,Ink);Oval(124,112+step*5,4,4,Ink);}
            g.Restore(start);
            if(sleep){Text("z",130,42+wave*3,18);Text("Z",145,21+wave*4,23);}
        }
        return bmp;
    }
    public static void Samples(){
        var d=new Duck();
        using(var b=new Bitmap(900,210))
        using(var g=Graphics.FromImage(b)){
            g.Clear(C("#FFFAEA"));int i=0;
            foreach(string m in new[]{"walk","love","eat","air","sleep"}){
                using(var f=d.Frame(360,1.28,m,i%3,false,0)) g.DrawImage(f,i++*180,14,180,180);
            }
            b.Save("preview.png",ImageFormat.Png);
        }
        using(var b=d.Frame(256,1,"idle",0,false,0))
        using(var ms=new MemoryStream())
        using(var w=new BinaryWriter(File.Create("duck.ico"))){
            b.Save(ms,ImageFormat.Png);w.Write(new byte[]{0,0,1,0,1,0,0,0,0,0,1,0,32,0});
            w.Write((int)ms.Length);w.Write(22);w.Write(ms.ToArray());
        }
    }
}
