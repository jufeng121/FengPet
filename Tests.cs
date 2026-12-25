using System;
using System.Drawing;
class Tests {
    public static int Run(){
        foreach(int hz in new[]{20,30,60,120}){
            var area=new Rectangle(-1920,-300,1920,1040);
            var m=new Motion{X=-400,Y=-500};
            for(int i=0;i<hz*2;i++)m.Step(area,156,1.0/hz,false);
            if(m.Air||m.Y!=584||m.V!=0)return 3;
            for(int i=0;i<hz;i++)m.Step(area,156,1.0/hz,true);
            if(Math.Abs(m.X+446.8)>.01)return 4;
            m.X=-3000;m.Step(area,156,0,true);
            if(m.X!=-1920||m.Direction!=1)return 5;
            m.X=150;m.Step(area,156,0,true);
            if(m.X!=-156||m.Direction!=-1)return 6;
        }
        var d=new Duck();
        foreach(int size in new[]{112,156,212})
        foreach(string mode in new[]{"walk","idle","sleep","eat","love","air"})
        for(int i=0;i<3;i++)
        using(var b=d.Frame(size,1.3,mode,i,i==1,0)){
            if(b.GetPixel(0,0).A!=0||b.GetPixel(size/2,size/2).A!=255)return 7;
        }
        return 0;
    }
}
