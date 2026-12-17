using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

// Compile with System.Drawing. All furniture is placed in 450 x 600 room coordinates.
class RoomArt {
    static Graphics g;
    const string wood="975844",milk="fff6dc",gold="ffc04e",rose="ef7770";
    static Color C(string hex){return ColorTranslator.FromHtml("#"+hex);}
    static void Fill(GraphicsPath path,string color,float edge){
        using(var b=new SolidBrush(C(color)))g.FillPath(b,path);
        if(edge>0)using(var p=new Pen(C(wood),edge){LineJoin=LineJoin.Round})g.DrawPath(p,path);
    }
    static void R(float x,float y,float w,float h,float radius,string color,float edge=0){
        using(var p=new GraphicsPath()){
            float d=radius*2;
            p.AddArc(x,y,d,d,180,90);p.AddArc(x+w-d,y,d,d,270,90);
            p.AddArc(x+w-d,y+h-d,d,d,0,90);p.AddArc(x,y+h-d,d,d,90,90);
            p.CloseFigure();Fill(p,color,edge);
        }
    }
    static void E(float x,float y,float w,float h,string color,float edge=0){
        using(var p=new GraphicsPath()){p.AddEllipse(x-w,y-h,w*2,h*2);Fill(p,color,edge);}
    }
    static void Line(float x,float y,float u,float v,string color,float width){
        using(var p=new Pen(C(color),width){StartCap=LineCap.Round,EndCap=LineCap.Round})g.DrawLine(p,x,y,u,v);
    }
    static void Flower(int x,int y,int size,string c){
        for(int k=0;k<5;k++){
            double angle=k*2*Math.PI/5;
            E(x+size*(float)Math.Sin(angle),y-size*(float)Math.Cos(angle),size*.73f,size*.73f,c);
        }
        E(x,y,size*.61f,size*.61f,gold);
    }
    static void Sakura(int x,int y,int size,string color){
        var state=g.Save();g.TranslateTransform(x,y);
        for(int j=0;j<5;j++){
            g.RotateTransform(72);
            E(0,-size*.64f,size*.36f,size*.53f,color);
            E(0,-size*.42f,size*.12f,size*.23f,"ff97ae");
        }
        E(0,0,size*.21f,size*.21f,"ffc85b");
        g.Restore(state);
    }
    static void Garden(){
        var random=new Random(513);
        using(var b=new Bitmap(900,1600))
        using(g=Graphics.FromImage(b)){
            g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(2,2);
            using(var sky=new LinearGradientBrush(new Point(0,0),new Point(0,660),C("a2dff0"),C("fff4df")))g.FillRectangle(sky,0,0,450,800);
            for(int k=0;k<7;k++){
                int x=random.Next(450),y=40+k*61;
                E(x,y,55,10,"fffdf0");E(x-16,y-8,19,17,"fffdf0");E(x+9,y-5,16,12,"fffdf0");
            }
            E(105,658,303,238,"b3d9c4");E(416,645,267,209,"a3ccbc");
            for(int i=-10;i<500;i+=34)E(i,553+random.Next(35),45,67,i%4==0?"83bfa0":"98d4ac");
            E(225,810,677,212,"c7e698");
            for(int y=540;y<605;y+=41)R(-5,y,460,17,5,"ffebc9",2);
            for(int x=1;x<460;x+=42)R(x,518,22,101,10,"fff7e0",2);
            for(int side=0;side<2;side++){
                var state=g.Save();
                if(side==1){g.TranslateTransform(450,0);g.ScaleTransform(-1,1);}
                E(21,624,73,17,"98c581");
                foreach(int w in new[]{64,53,15}){
                    string c=w==64?"935653":w==53?"bb7561":"dc9277";
                    int offset=w==15?13:0;
                    Line(2+offset,606,30+offset,350,c,w);
                    Line(30+offset,350,-16+offset,174,c,w);
                    Line(21+offset,393,82+offset,264,c,w*.45f);
                    Line(82+offset,264,137+offset,229,c,w*.26f);
                }
                for(int layer=0;layer<3;layer++){
                    for(int i=0;i<19;i++){
                        int x=i*14-27, y=290-(int)(Math.Pow(i/18.0,1.55)*278)-layer*92+random.Next(-19,19);
                        int size=random.Next(40,75);
                        E(x,y,size,size*.89f,"da7895");
                        E(x,y-5,size,size*.89f,layer==0?"f799b5":layer==1?"ffb4c8":"ffd0d5");
                        for(int j=0;j<6;j++)Sakura(x+random.Next(-38,39),y+random.Next(-27,32),random.Next(6,16),j%2==0?"ffebea":"ffcedd");
                    }
                }
                for(int i=0;i<12;i++){
                    int x=random.Next(0,90),y=random.Next(606,668);
                    E(x,y,27,23,"80ba83");E(x,y-5,23,20,"9dd890");Sakura(x,y,10,"fff2ef");
                }
                g.Restore(state);
            }
            E(225,822,410,145,"ffdcba");
            for(int i=0;i<95;i++){
                int x=random.Next(450),y=random.Next(674,800);
                E(x,y,random.Next(3,7),2,i%2==0?"fff6ee":"f8a7b3");
            }
            for(int x=0;x<=450;x+=18)Sakura(x,random.Next(789,807),random.Next(10,20),x%4==0?"fff2ee":"ffb4c3");
            b.Save("Assets/Resources/Garden.png",ImageFormat.Png);
            using(var thumb=new Bitmap(b,450,800))thumb.Save("Library/GardenPreview.png",ImageFormat.Png);
        }
        using(var b=new Bitmap(64,64))
        using(g=Graphics.FromImage(b)){
            g.SmoothingMode=SmoothingMode.AntiAlias;
            g.TranslateTransform(32,32);g.RotateTransform(32);
            E(0,0,15,30,"ee779e");E(-2,-2,13,27,"ffc3d6");E(-5,-7,6,16,"ffe5ee");
            b.Save("Assets/Resources/Petal.png",ImageFormat.Png);
        }
        using(var b=new Bitmap(804,1110))
        using(g=Graphics.FromImage(b)){
            g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(2,2);
            using(var clip=new GraphicsPath()){
                clip.AddArc(0,0,44,44,180,90);clip.AddArc(358,0,44,44,270,90);
                clip.AddArc(358,511,44,44,0,90);clip.AddArc(0,511,44,44,90,90);
                clip.CloseFigure();g.SetClip(clip);
            }
            using(var sky=new LinearGradientBrush(new Point(0,0),new Point(0,555),C("fff9f3"),C("ffe3ec")))g.FillRectangle(sky,0,0,402,555);
            for(int i=0;i<18;i++){
                int x=i*24;
                E(x,553,33,random.Next(20,45),"ffc9d9");
                Sakura(x,random.Next(528,555),random.Next(9,21),"fff6f6");
                if(i<4||i>13)Sakura(x,random.Next(0,29),random.Next(11,21),"ffdee5");
            }
            b.Save("Assets/Resources/GardenBowl.png",ImageFormat.Png);
        }
    }
    static void Poly(string c,params int[] coords){
        Point[] points=new Point[coords.Length/2];
        for(int i=0;i<points.Length;i++)points[i]=new Point(coords[i*2],coords[i*2+1]);
        using(var brush=new SolidBrush(C(c)))g.FillPolygon(brush,points);
    }
    static void Glow(int x,int y,int r,string color,int alpha){
        using(var path=new GraphicsPath()){
            path.AddEllipse(x-r,y-r,2*r,2*r);
            using(var light=new PathGradientBrush(path)){
                light.CenterColor=Color.FromArgb(alpha,C(color));
                light.SurroundColors=new[]{Color.FromArgb(0,C(color))};
                g.FillPath(light,path);
            }
        }
    }
    static void Star(int x,int y,int s,string c){
        Poly(c,x,y-s*2,x+s/3,y-s/3,x+s,y,x+s/3,y+s/3,x,y+2*s,x-s/3,y+s/3,x-s,y,x-s/3,y-s/3);
    }
    static void Pine(int x,int y,int h,string c){
        Line(x,y,x,y-h/2,c,h*.064f);
        for(int i=0;i<3;i++){
            int w=h*(14+i*5)/100,top=y-h+i*h/5;
            Poly(c,x,top,x-w,top+h*45/100,x,top+h*39/100,x+w,top+h*45/100);
        }
    }
    static void Tent(int x,int y,float scale){
        var state=g.Save();g.TranslateTransform(x,y);g.ScaleTransform(scale,scale);
        E(0,0,86,12,"28294e");
        Poly("9e5143",-80,0,-27,-92,33,-89,79,0);
        Poly("f49757",-27,-89,31,-86,74,-5,23,-5);
        Poly("ffd685",-76,-4,-27,-90,26,-4);
        Poly("6b4453",-60,-3,-27,-68,8,-3);
        Poly("ffc16b",-55,-3,-27,-53,2,-3);
        Line(-27,-91,24,-4,"fff2b5",4);Line(-27,-91,-77,-4,"fff2b5",4);
        R(17,-52,19,24,5,"7f4651");R(20,-49,13,18,3,"ffeb99");
        Glow(26,-40,38,"ffcb62",150);Glow(-27,-20,34,"ffce7a",165);
        g.Restore(state);
    }
    static void Fire(int x,int y){
        var state=g.Save();g.TranslateTransform(x,y);
        E(0,7,49,12,"543d60");Glow(0,-10,88,"ff9950",185);
        for(int i=-2;i<=2;i++)E(i*16,9-i*i,10,6,"85718c");
        Line(-23,4,20,-5,"7b4340",10);Line(24,4,-20,-6,"995641",10);
        E(24,4,5,5,"ffc47a");E(-23,4,5,5,"ffc47a");
        E(0,-13,18,15,"ff793d");Poly("ff793d",-17,-10,-23,-38,-10,-28,1,-56,10,-27,19,-35,17,-9);
        E(0,-11,12,11,"ffda5a");Poly("ffda5a",-12,-10,-6,-35,0,-23,7,-31,12,-9);
        E(1,-9,6,8,"fff7ba");g.Restore(state);
    }
    static void CampScene(bool room){
        int h=room?600:800,horizon=room?133:483;
        var rng=new Random(812);
        using(var b=new Bitmap(900,h*2))
        using(g=Graphics.FromImage(b)){
            g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(2,2);
            using(var sky=new LinearGradientBrush(new Point(0,0),new Point(0,horizon+20),C("151f49"),C("9979c5")))g.FillRectangle(sky,0,0,450,horizon+20);
            Glow(206,horizon-20,204,"ffb9be",108);
            for(int i=0;i<210;i++){
                int x=rng.Next(450),y=rng.Next(horizon);
                float r=.45f+(float)rng.NextDouble();
                E(x,y,r,r,i%2==0?"b6d9fe":"fff7cf");
                if(i%14==0)Star(x,y,4,"fff3c6");
            }
            int mx=room?313:407,my=room?66:184;
            Glow(mx,my,70,"ffeda7",95);
            E(mx,my,26,26,"fff3bf");E(mx+9,my-7,23,23,room?"514b84":"423e79");
            Star(mx+12,my,5,"ffea8e");
            Poly("514e8b",-10,horizon,64,horizon-71,123,horizon-25,183,horizon-59,279,horizon,356,horizon-78,480,horizon-19,480,horizon+15,-10,horizon+15);
            for(int i=0;i<47;i++)Pine(i*10,horizon+8,rng.Next(24,63),"39396d");
            using(var ground=new LinearGradientBrush(new Point(0,horizon),new Point(0,h),C("3a4770"),C("262747")))g.FillRectangle(ground,0,horizon,450,h-horizon);
            for(int i=0;i<9;i++){
                int x=i*13;
                Pine(x,horizon+34,room?100-x/2:260-x*2,"252951");
                Pine(450-x,horizon+31,room?95-x/2:241-x*2,"202849");
            }
            for(int i=0;i<135;i++){
                int x=rng.Next(450),y=rng.Next(horizon+25,h);
                E(x,y,4,1.6f,i%2==0?"54628a":"494474");
            }
            if(room){
                Tent(88,189,1.03f);Tent(378,170,.8f);Fire(226,178);
                E(225,415,204,146,"22243e");E(225,408,202,144,"deb493");
                E(225,408,196,138,"7775a9");E(225,408,177,120,"535689");
                for(int i=0;i<20;i++)Star(225+(int)(186*Math.Cos(i*Math.PI/10)),408+(int)(129*Math.Sin(i*Math.PI/10)),5,"ffdd9b");
                Star(225,408,27,"7873a4");
                E(381,255,36,10,"232747");R(347,230,68,23,10,"ed8669");
                E(381,231,34,9,"ffe6b3");
                for(int i=0;i<6;i++)E(360+8*i,230-i%2*3,4,6,"714442");
            }else{
                Tent(54,602,.94f);Fire(390,620);
                for(int side=0;side<2;side++)for(int j=0;j<7;j++){
                    int x=side==0?j*17:450-j*17;
                    E(x,685+j%3*12,31,19,"32365e");
                    Star(x,673+j%3*12,4,"ffd789");
                }
            }
            for(int j=0;j<16;j++){
                int x=j*30, y=(room?4:12)+(int)((room?21:41)*Math.Sin(j*Math.PI/15));
                int ny=(room?4:12)+(int)((room?21:41)*Math.Sin((j+1)*Math.PI/15));
                Line(x,y,x+30,ny,"161731",2);Line(x,y,x,y+6,"161731",3);
                Glow(x,y+10,17,"ffbc64",139);E(x,y+10,4,5,j%3==1?"ffc4a2":"fff2a5");
            }
            b.Save("Assets/Resources/"+(room?"CampRoom":"Camp")+".png",ImageFormat.Png);
            using(var preview=new Bitmap(b,450,h))preview.Save("Library/"+(room?"CampRoom":"Camp")+".png",ImageFormat.Png);
        }
    }
    static void CampArt(){
        CampScene(false);CampScene(true);
        using(var b=new Bitmap(804,1110))
        using(g=Graphics.FromImage(b)){
            g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(2,2);
            using(var clip=new GraphicsPath()){
                clip.AddArc(0,0,44,44,180,90);clip.AddArc(358,0,44,44,270,90);
                clip.AddArc(358,511,44,44,0,90);clip.AddArc(0,511,44,44,90,90);
                clip.CloseFigure();g.SetClip(clip);
            }
            using(var fill=new LinearGradientBrush(new Point(0,0),new Point(0,555),C("bcd6f5"),C("e5e4fb")))g.FillRectangle(fill,0,0,402,555);
            for(int i=0;i<20;i++){
                Pine(i*22,565,35+i*47%45,"c2c5eb");
                if(i%3!=0)Star(i*21,17+i*29%49,5,"fff5d2");
            }
            for(int i=0;i<13;i++)Pine(i*34,560,21+i*19%40,"adbcdf");
            b.Save("Assets/Resources/CampBowl.png",ImageFormat.Png);
        }
    }
    static void Main(string[] args){
        if(args.Length>0&&args[0]=="camp"){CampArt();return;}
        bool spring=args.Length>0&&args[0]=="garden";
        if(spring)Garden();
        using(var b=new Bitmap(1350,1800))
        using(g=Graphics.FromImage(b)){
            g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(3,3);
            g.Clear(C(spring?"fff0ee":"ffebc8"));
            for(int i=0;i<450;i+=30)R(i,0,14,200,1,spring?"ffd1df":"ffe0b0");
            for(int y=185;y<610;y+=47){
                R(-2,y,454,47,1,(y/47)%2==0?"f7cb92":"ffd69f");
                Line(0,y,450,y,"edb980",2);
                for(int x=(y/47)%2*93;x<450;x+=186){
                    Line(x,y,x,y+47,"edb980",2);
                    Line(x+20,y+12,x+60,y+12,"ffdfb2",3);
                    Line(x+53,y+33,x+72,y+33,"efbd86",2);
                }
            }
            R(-3,164,456,25,2,"d7915d",3);Line(0,169,450,169,"ffd197",5);
            // Sunny window, gathered curtains and a little bunting.
            R(143,22,164,122,24,milk,4);R(152,31,146,104,17,"9edfee");
            E(260,60,20,20,"ffda65");E(186,72,26,9,milk);E(178,65,12,12,milk);
            E(206,106,31,9,milk);E(215,99,12,12,milk);
            if(spring){
                Line(159,100,211,48,wood,6);
                for(int i=0;i<9;i++)Sakura(165+i*6,90-i*6+i%2*13,12,i%2==0?"ffdeea":"ffabc3");
            }
            Line(225,30,225,139,milk,8);Line(149,86,299,86,milk,7);
            R(130,135,190,13,6,"edac70",3);
            for(int side=0;side<2;side++){
                var state=g.Save();if(side==1){g.TranslateTransform(450,0);g.ScaleTransform(-1,1);}
                E(144,54,24,45,"f08d7c",3);E(139,110,17,26,"f08d7c",3);
                Line(149,24,137,81,"ffc09e",5);R(122,82,32,12,6,gold,2);
                Line(0,13,70,43,wood,2);Line(70,43,140,16,wood,2);
                for(int j=0;j<5;j++){
                    int x=13+28*j,y=41-Math.Abs(2-j)*11;
                    using(var p=new GraphicsPath()){
                        p.AddPolygon(new[]{new Point(x-10,y),new Point(x+10,y),new Point(x,y+19)});
                        Fill(p,new[]{rose,"7bc5ac",gold,"ab9cda",rose}[j],1.5f);
                    }
                }
                g.Restore(state);
            }
            // Reading shelf and a potted daisy.
            R(16,129,95,12,5,"dc935e",3);
            for(int i=0;i<4;i++){
                int h=34+i%3*7;
                R(25+i*17,129-h,17,h,4,new[]{rose,"81b6cf","8bc59a",gold}[i],2);
                Line(30+i*17,119,37+i*17,119,milk,3);
            }
            Line(108,197,108,131,"588c59",4);E(96,158,13,7,"83bf70",2);
            E(119,148,12,7,"9ace71",2);Flower(108,127,10,milk);
            R(88,174,40,34,10,"dd8460",3);R(84,169,48,12,5,"ffaf70",3);
            // Oval mirror with wooden feet.
            E(390,202,49,9,"dcaa77");R(351,186,78,14,6,"d28e60",3);
            E(390,130,42,62,"fbba76",3);E(390,130,34,53,"c2e6ea",2);
            Line(370,129,398,95,milk,7);Line(379,142,408,107,milk,4);
            Flower(413,84,8,rose);
            // Blanket, pillow, sunflower dish and braided oval rug.
            E(66,244,65,13,"dcaa77");R(9,182,85,57,16,"b97958",3);
            R(13,196,113,54,16,"e79971",3);R(17,185,73,36,14,milk,2);
            R(24,205,99,37,14,"a99bde",3);Line(35,213,110,213,"d9c8f8",5);
            Flower(79,228,6,milk);
            E(381,254,48,10,"dcaa77");R(341,226,80,30,14,rose,3);
            E(381,226,39,13,milk,3);
            for(int i=0;i<7;i++)E(353+i*9,226-i%3*4,5,7,"784938",1);
            E(225,416,193,132,"e5ad78");E(225,410,193,132,"77b9a9",3);
            E(225,410,184,123,"ffedc5");E(225,410,179,118,"9dd6bf");
            E(225,410,163,103,"bde6c9");
            foreach(int side in new[]{-1,1}){
                Flower(225+side*143,410,8,milk);Flower(225+side*111,470,5,milk);
                Flower(225+side*111,350,5,milk);
            }
            if(spring){
                E(225,410,179,118,"ef9bb5");E(225,410,163,103,"ffdae3");
                Sakura(225,410,62,"ffedf0");
                for(int i=0;i<12;i++)Sakura(225+(int)(143*Math.Cos(i*Math.PI/6)),410+(int)(83*Math.Sin(i*Math.PI/6)),11,"fff9f4");
            }
            b.Save(spring?"Assets/Resources/GardenRoom.png":"Assets/Resources/HamRoom.png",ImageFormat.Png);
            using(var thumb=new Bitmap(b,450,600))thumb.Save("Library/RoomPreview.png",ImageFormat.Png);
        }
    }
}
