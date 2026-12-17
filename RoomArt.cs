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
    static void Coral(int x,int y,float scale,string c,string hi){
        var state=g.Save();g.TranslateTransform(x,y);g.ScaleTransform(scale,scale);
        foreach(int d in new[]{-1,1}){
            int h=d==1?22:42;
            Line(0,-h,d*26,-h-19,c,13);Line(d*26,-h-19,d*26,-h-51,c,12);
            Line(d*26,-h-26,d*42,-h-34,c,10);Line(d*42,-h-34,d*42,-h-45,c,10);
            Line(d*26-2,-h-49,d*26-2,-h-38,hi,4);
            E(d*42,-h-45,3,3,hi);
        }
        Line(0,0,0,-79,c,16);Line(0,-77,12,-92,c,13);Line(12,-92,12,-108,c,12);
        Line(0,-71,-11,-86,c,11);Line(-11,-86,-11,-113,c,10);
        Line(-3,-16,-3,-67,hi,4);Line(-12,-110,-12,-98,hi,3);
        g.Restore(state);
    }
    static void Shell(int x,int y,float size){
        var state=g.Save();g.TranslateTransform(x,y);g.ScaleTransform(size,size);
        E(0,6,50,12,"609da9");
        for(int i=-3;i<=3;i++){
            var a=g.Save();g.RotateTransform(i*20);
            E(0,-27,14,31,"ef98ae");E(0,-28,11,27,"ffccc6");E(0,-29,5,23,"ffe5d1");g.Restore(a);
        }
        E(0,-4,41,13,"cc759c");E(0,-1,39,10,"ffc4b7");
        Glow(0,-19,35,"fff3ba",220);E(0,-19,16,16,"d4e3ff");E(-2,-22,13,12,"fff6ee");E(-6,-26,5,5,"ffffff");
        g.Restore(state);
    }
    static void Reef(bool room){
        int h=room?600:800,shore=room?210:693;
        var rng=new Random(4500);
        using(var b=new Bitmap(900,h*2))
        using(g=Graphics.FromImage(b)){
            g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(2,2);
            using(var water=new LinearGradientBrush(new Point(0,0),new Point(0,h),C("5ae8d5"),C("20235f"))){
                water.InterpolationColors=new ColorBlend{Positions=new[]{0f,.22f,.6f,1f},Colors=new[]{C("92f9df"),C("27b9c4"),C("166694"),C("28295c")}};
                g.FillRectangle(water,0,0,450,h);
            }
            Glow(161,0,260,"e2ffff",155);
            using(var shaft=new LinearGradientBrush(new Point(0,0),new Point(0,shore),Color.FromArgb(74,235,255,244),Color.Transparent))
                for(int i=0;i<12;i++){
                    int x=rng.Next(-20,490);
                    g.FillPolygon(shaft,new[]{new Point(x,0),new Point(x+rng.Next(6,33),0),new Point(x-92,shore),new Point(x-178,shore)});
                }
            using(var pen=new Pen(Color.FromArgb(110,239,255,243),2))
                for(int j=0;j<55;j++)g.DrawEllipse(pen,rng.Next(-100,450),rng.Next(-10,40),rng.Next(33,168),rng.Next(5,15));
            for(int i=0;i<155;i++){
                int x=rng.Next(450),y=rng.Next(shore);
                Glow(x,y,rng.Next(2,8),"adfff6",rng.Next(65,180));
                if(i%11==0)Star(x,y,3,"d6fffc");
            }
            for(int i=0;i<16;i++){
                int x=i*30;
                E(x,shore+20,54,50+Math.Abs(x-225)/3,room?"258ca4":"204675");
                E(x,shore+14,35,18+Math.Abs(x-225)/4,room?"346d94":"303768");
            }
            using(var sand=new LinearGradientBrush(new Point(0,shore-35),new Point(0,h),C("a4e9da"),C("8187c3")))
                g.FillEllipse(sand,-435,shore-34,1320,2*(h-shore+64));
            for(int i=0;i<100;i++)E(rng.Next(450),rng.Next(shore+5,h),rng.Next(2,6),1.4f,"c0f3e6");
            foreach(int d in new[]{-1,1}){
                var state=g.Save();if(d==1){g.TranslateTransform(450,0);g.ScaleTransform(-1,1);}
                for(int i=0;i<6;i++){
                    int y=shore-13;
                    using(var p=new Pen(C(i%2==0?"38cbb6":"209f9c"),11){StartCap=LineCap.Round})
                        g.DrawBezier(p,14+i*11,y-rng.Next(75,room?147:210),i*11-33,y-87,i*14+47,y-67,i*10,y);
                }
                Coral(68,shore-12,.65f,"ab85df","ecc7ff");
                Coral(29,shore-15,room?1.04f:1.37f,"f5829b","ffd7b9");
                for(int i=0;i<6;i++){
                    E(i*16,shore-10,21,16,"4d548d");E(i*16,shore-17,18,10,"777ac1");
                }
                Shell(76,shore-7,.78f);g.Restore(state);
            }
            if(room){
                E(225,410,202,135,"6688b6");E(225,406,200,132,"f8ead5");
                E(225,406,189,122,"62c6cb");E(225,406,171,106,"9ce3de");
                for(int j=0;j<22;j++)E(225+180*(float)Math.Cos(j*Math.PI/11),406+114*(float)Math.Sin(j*Math.PI/11),4,4,"fff4db");
                Shell(228,180,1.38f);
                E(381,242,32,13,"e98aa1");E(381,238,32,10,"ffdcc4");
                for(int i=0;i<6;i++)E(360+i*8,236-i%2*4,4,6,"73483d");
            }
            for(int i=0;i<8;i++)Coral(i*62,h+34+i%3*7,.55f,i%2==0?"6584bf":"6471af","94bae0");
            b.Save("Assets/Resources/"+(room?"OceanRoom":"Ocean")+".png",ImageFormat.Png);
            using(var thumb=new Bitmap(b,450,h))thumb.Save("Library/"+(room?"OceanRoom":"Ocean")+".png",ImageFormat.Png);
        }
    }
    static void OceanArt(){
        Reef(false);Reef(true);
        using(var b=new Bitmap(804,1110))
        using(g=Graphics.FromImage(b)){
            g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(2,2);
            using(var clip=new GraphicsPath()){
                clip.AddArc(0,0,44,44,180,90);clip.AddArc(358,0,44,44,270,90);
                clip.AddArc(358,511,44,44,0,90);clip.AddArc(0,511,44,44,90,90);
                clip.CloseFigure();g.SetClip(clip);
            }
            using(var water=new LinearGradientBrush(new Point(0,0),new Point(0,555),C("e2fff6"),C("9de1e8")))g.FillRectangle(water,0,0,402,555);
            for(int i=0;i<12;i++)Coral(8+i*36,570,.27f+i%3*.09f,i%2==0?"72c7d3":"82d2cb","a5eee0");
            for(int i=0;i<11;i++)E(i*40,565,32,22,"d5eeea");
            b.Save("Assets/Resources/OceanBowl.png",ImageFormat.Png);
        }
        using(var b=new Bitmap(256,256))
        using(g=Graphics.FromImage(b)){
            g.SmoothingMode=SmoothingMode.AntiAlias;
            using(var pen=new Pen(C("bcf7ed"),9))g.DrawEllipse(pen,15,15,226,226);
            using(var pen=new Pen(Color.White,15){StartCap=LineCap.Round,EndCap=LineCap.Round})g.DrawArc(pen,34,34,188,188,202,48);
            E(194,183,11,11,"ffffff");b.Save("Assets/Resources/OceanBubble.png",ImageFormat.Png);
        }
        using(var b=new Bitmap(256,256))
        using(g=Graphics.FromImage(b)){
            g.SmoothingMode=SmoothingMode.AntiAlias;
            Glow(128,116,128,"ffc1ff",170);
            for(int i=-2;i<=2;i++){
                int x=128+i*28;
                using(var p=new Pen(C(i%2==0?"ffd2fc":"dbadff"),10){EndCap=LineCap.Round})
                    g.DrawBezier(p,x,119,x-45,171,x+46,183,x,235-i*i*13);
            }
            E(128,102,92,74,"bd8ee5");E(128,95,91,72,"f7b7eb");
            for(int i=0;i<5;i++)E(56+i*36,133,21,24,"ffdaf9");
            E(89,62,21,12,"fff3ff");E(120,48,7,6,"fff3ff");
            foreach(int x in new[]{101,155}){E(x,105,7,10,"604582");E(x-1,101,3,3,"ffffff");}
            E(128,114,6,4,"995d9f");b.Save("Assets/Resources/OceanJelly.png",ImageFormat.Png);
        }
        using(var b=new Bitmap(192,112))
        using(g=Graphics.FromImage(b)){
            g.SmoothingMode=SmoothingMode.AntiAlias;
            Poly("ff9b58",4,21,68,56,4,97);E(103,35,34,31,"ff9b58");E(111,60,74,45,"ffbd57");
            E(91,60,13,43,"fff6d9");E(59,60,7,30,"fff6d9");E(119,75,19,11,"f98b57");
            E(150,50,10,13,"3c3764");E(152,46,4,4,"ffffff");E(154,71,10,5,"f68370");
            b.Save("Assets/Resources/OceanFish.png",ImageFormat.Png);
        }
    }
    static void BlossomCloud(Random rng,int x,int y,int r){
        for(int i=0;i<8;i++){
            double angle=i*Math.PI/4;
            int a=x+(int)(r*.63*Math.Cos(angle)),b=y+(int)(r*.45*Math.Sin(angle));
            E(a,b+4,r*.54f,r*.46f,"df7999");
        }
        for(int i=0;i<8;i++){
            double angle=i*Math.PI/4;
            int a=x+(int)(r*.63*Math.Cos(angle)),b=y+(int)(r*.45*Math.Sin(angle));
            E(a,b,r*.54f,r*.46f,i<4?"f999b6":"ffc5d3");
        }
        E(x,y-4,r*.8f,r*.58f,"ffb1ca");
        for(int i=0;i<18;i++){
            int a=x+rng.Next(-r,r),b=y+rng.Next(-r/2,r/2);
            Sakura(a,b,rng.Next(4,12),i%3==0?"fff4ee":"ffd6df");
        }
    }
    static void Picnic(){
        var rng=new Random(317);
        using(var b=new Bitmap(1350,1800))
        using(g=Graphics.FromImage(b)){
            g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(3,3);
            using(var sky=new LinearGradientBrush(new Point(0,0),new Point(0,137),C("a1e4ee"),C("fffae1")))
                g.FillRectangle(sky,0,0,450,160);
            E(266,54,23,23,"fff6c1");E(229,64,40,6,milk);E(218,58,15,10,milk);
            E(93,146,208,72,"b8d9bd");E(382,149,166,84,"9fcdc0");
            for(int i=0;i<20;i++)E(i*25,126,24,rng.Next(18,36),i%2==0?"a0ce91":"8bc391");
            using(var water=new LinearGradientBrush(new Point(0,124),new Point(0,212),C("71c6ce"),C("cbf4e0")))
                g.FillRectangle(water,0,124,450,97);
            for(int i=0;i<60;i++){
                int x=rng.Next(450),y=rng.Next(132,201);
                Line(x,y,x+rng.Next(6,22),y,"dffff0",2);
            }
            // Lacquered arch bridge on the far shore.
            for(int i=0;i<2;i++){
                using(var pen=new Pen(C(i==0?"984848":"e4675c"),i==0?12:7))
                    g.DrawBezier(pen,131,145-i*20,187,106-i*20,263,106-i*20,319,145-i*20);
                for(int j=-3;j<=3;j++){
                    int x=225+28*j,y=113+3*j*j;
                    Line(x,y,x,y-23,"b65249",6);E(x,y-24,4,4,"ffd77a",1);
                }
            }
            using(var grass=new LinearGradientBrush(new Point(0,178),new Point(0,600),C("d9eda6"),C("98d69c")))
                g.FillEllipse(grass,-576,184,1602,1050);
            for(int i=0;i<235;i++){
                int x=rng.Next(450),y=rng.Next(204,600);
                E(x,y,rng.Next(2,6),2,i%3==0?"fbd2dc":"e7f6b7");
            }
            foreach(int side in new[]{0,1}){
                var state=g.Save();
                if(side==1){g.TranslateTransform(450,0);g.ScaleTransform(-1,1);}
                E(37,209,80,18,"99c683");
                foreach(int w in new[]{58,50}){
                    string c=w==58?"8c5148":"bc7860";
                    Line(18,194,45,114,c,w);Line(45,114,14,44,c,w);
                    Line(43,120,107,56,c,w*.48f);Line(105,56,151,36,c,w*.33f);
                }
                Line(31,162,43,125,"e29c75",7);
                for(int i=0;i<8;i++)E(i*14,193+rng.Next(14),17,15,i%2==1?"83bb7b":"96cd7d");
                for(int i=0;i<12;i++)Flower(rng.Next(100),rng.Next(183,212),4,i%2==0?milk:"ffadc4");
                BlossomCloud(rng,14,79,52);BlossomCloud(rng,92,47,47);
                BlossomCloud(rng,156,3,43);BlossomCloud(rng,51,-4,64);
                for(int i=0;i<21;i++){
                    int x=rng.Next(0,112),y=rng.Next(552+x/4,611);
                    E(x,y,17,11,"74b77a");E(x,y-3,15,9,"8ece7b");
                    Flower(x,y-6,rng.Next(4,9),i%3==0?"fffde6":"ffb2c6");
                }
                g.Restore(state);
            }
            // Gingham cloth and a stitched hem.
            var cloth=g.Save();g.TranslateTransform(224,408);g.RotateTransform(-6);
            R(-161,-113,326,243,18,"8abb83");R(-163,-120,326,243,18,milk,2);
            using(var mask=new GraphicsPath()){
                mask.AddRectangle(new Rectangle(-155,-112,310,227));g.SetClip(mask);
                using(var pink=new SolidBrush(Color.FromArgb(92,255,131,150)))
                    for(int i=-180;i<180;i+=42){
                        g.FillRectangle(pink,i,-120,21,250);g.FillRectangle(pink,-165,i,335,21);
                    }
                g.ResetClip();
            }
            using(var stitch=new Pen(C("da857e"),1.6f){DashPattern=new float[]{4,3}})
                g.DrawRectangle(stitch,-149,-106,298,215);
            foreach(int x in new[]{-135,135})foreach(int y in new[]{-91,94})Sakura(x,y,11,"ff97b5");
            g.Restore(cloth);
            // Woven basket with a cloth liner, a bottle and three-colour dango.
            E(388,245,55,10,"9ebe7f");
            R(415,169,24,65,9,"57c1b2",2);R(414,161,26,17,5,milk,2);Flower(427,193,5,milk);
            using(var handle=new Pen(C(wood),6))g.DrawArc(handle,356,163,47,62,180,180);
            R(342,201,74,44,10,"e7a45d",3);
            for(int i=0;i<5;i++)Line(351+i*14,216,351+i*14,239,"c78049",4);
            for(int i=0;i<3;i++)Line(346,217+i*9,412,217+i*9,"ffd384",3);
            foreach(int x in new[]{359,377,395}){
                E(x,199,11,12,"f46965",2);E(x+4,189,6,3,"7baa54");E(x-4,188,5,3,"94cb67");
            }
            R(338,201,82,12,5,"fff5d8",2);Sakura(377,218,12,"ffc7d1");
            E(255,509,41,15,"e29494");E(255,505,41,15,milk,2);
            for(int i=0;i<2;i++){
                int y=497+i*11;
                Line(228,y,286,y,"b9744f",3);
                for(int j=0;j<3;j++)E(235+14*j,y,7,7,new[]{"ff98ad","fff8de","a2d37b"}[j],1);
            }
            b.Save("Assets/Resources/GardenRoom.png",ImageFormat.Png);
            using(var thumb=new Bitmap(b,450,600))thumb.Save("Library/Picnic.png",ImageFormat.Png);
        }
        using(var b=new Bitmap(168,96))
        using(g=Graphics.FromImage(b)){
            g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(4,4);
            E(21,19,18,3,"69bec1");E(21,15,12,6,milk);E(28,8,7,7,milk);
            E(35,10,4,2,"f6a444");E(30,7,1.5f,1.5f,wood);E(19,15,6,3,"ffe0b9");
            b.Save("Assets/Resources/PicnicDuck.png",ImageFormat.Png);
        }
        using(var b=new Bitmap(336,504))
        using(g=Graphics.FromImage(b)){
            g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(3,3);g.TranslateTransform(-9,-78);
            foreach(int x in new[]{24,106}){
                Line(x,83,x,230,"965a47",5);Line(x,85,x,225,"ffd596",2);
                Sakura(x,96,11,"fff3ef");
            }
            R(13,226,104,17,8,"d28b59",3);R(18,215,94,18,9,"fff2cd",2);
            b.Save("Assets/Resources/PicnicSwing.png",ImageFormat.Png);
        }
        using(var b=new Bitmap(128,128))
        using(g=Graphics.FromImage(b)){
            g.SmoothingMode=SmoothingMode.AntiAlias;
            Sakura(64,64,53,"ffb7cc");
            b.Save("Assets/Resources/PicnicFlower.png",ImageFormat.Png);
        }
    }
    static void Whale(){
        using(var b=new Bitmap(900,450))
        using(g=Graphics.FromImage(b)){
            g.SmoothingMode=SmoothingMode.AntiAlias;
            g.ScaleTransform(3,3);
            using(var shape=new GraphicsPath()){
                shape.AddBezier(16,91,8,36,75,20,129,37);
                shape.AddBezier(129,37,176,50,193,95,232,65);
                shape.AddBezier(232,65,214,60,207,42,211,30);
                shape.AddBezier(211,30,230,31,245,42,246,54);
                shape.AddBezier(246,54,254,36,273,32,290,39);
                shape.AddBezier(290,39,283,57,269,69,253,68);
                shape.AddBezier(253,68,233,133,134,139,85,134);
                shape.AddBezier(85,134,48,131,19,119,16,91);
                using(var grad=new LinearGradientBrush(new Point(0,30),new Point(0,130),C("66dded"),C("8372db")))g.FillPath(grad,shape);
                using(var edge=new Pen(C("b8fffe"),3))g.DrawPath(edge,shape);
                var old=g.Save();g.SetClip(shape);
                E(95,146,99,44,"defbff");
                for(int i=0;i<6;i++)Line(42+i*17,105,55+i*17,138,"acdff4",2);
                g.Restore(old);
            }
            using(var fin=new GraphicsPath()){
                fin.AddBezier(122,93,134,117,166,131,184,116);
                fin.AddBezier(184,116,164,96,149,87,122,93);
                Fill(fin,"a2e6fd",0);
            }
            E(62,79,6,8,"254574");E(64,76,2,2,milk);
            E(74,91,10,5,"ffabc7");
            using(var pen=new Pen(C("344478"),2.5f))g.DrawArc(pen,28,82,18,12,8,164);
            for(int i=0;i<8;i++)E(88+i*13,51+i*4+(i%2)*7,2+i%3,2+i%3,"c8faff");
            E(47,51,7,3,"bbfffd");
            b.Save("Assets/Resources/OceanWhale.png",ImageFormat.Png);
        }
    }
    static void OrbitPlanet(int x,int y,int r,bool ring){
        var saved=g.Save();g.TranslateTransform(x,y);g.RotateTransform(ring?-19:24);
        if(ring)using(var pen=new Pen(C("ffc1c7"),r*.15f))g.DrawEllipse(pen,-1.68f*r,-.29f*r,3.36f*r,.58f*r);
        using(var shape=new GraphicsPath()){
            shape.AddEllipse(-r,-r,r*2,r*2);
            using(var grad=new LinearGradientBrush(new Point(0,-r),new Point(0,r),C(ring?"fff7a4":"a7fbff"),C(ring?"f37893":"596fe6")))g.FillPath(grad,shape);
            var s=g.Save();g.SetClip(shape);
            for(int i=0;i<5;i++)using(var pen=new Pen(Color.FromArgb(i%2==0?105:48,C("fff5f1")),r*(i==1?.2f:.065f)))
                g.DrawArc(pen,-2*r,(-2.7f+i*.34f)*r,4*r,2*r,45,90);
            E(-.41f*r,-.62f*r,.14f*r,.07f*r,"fff7df");
            g.Restore(s);
        }
        if(ring){
            using(var pen=new Pen(C("ffeec6"),r*.15f))g.DrawArc(pen,-1.68f*r,-.29f*r,3.36f*r,.58f*r,0,180);
            using(var pen=new Pen(C("fffcef"),1.6f))g.DrawArc(pen,-1.84f*r,-.39f*r,3.68f*r,.78f*r,0,180);
        }
        g.Restore(saved);
    }
    static void Galaxy(string id,int w,int h){
        bool room=id=="SpaceRoom",board=id=="SpaceBowl";
        using(var b=new Bitmap(w*2,h*2))
        using(g=Graphics.FromImage(b)){
            g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(2,2);
            if(board)using(var clip=new GraphicsPath()){
                clip.AddArc(0,0,44,44,180,90);clip.AddArc(358,0,44,44,270,90);
                clip.AddArc(358,511,44,44,0,90);clip.AddArc(0,511,44,44,90,90);
                clip.CloseFigure();g.SetClip(clip);
            }
            using(var grad=new LinearGradientBrush(new Point(0,0),new Point(0,h),C(board?"efedff":"181640"),C(board?"c4c9ff":"8752b3")))g.FillRectangle(grad,0,0,w,h);
            var rand=new Random(392);
            if(!board)for(int i=0;i<55;i++){
                int xx=rand.Next(w),yy=(int)(h*.57-xx*.65)+rand.Next(-122,122);
                using(var p=new GraphicsPath()){
                    p.AddEllipse(xx-106,yy-91,212,182);
                    using(var glow=new PathGradientBrush(p)){
                        glow.CenterColor=Color.FromArgb(52,C(i%3==0?"55beff":"eb7cfe"));
                        glow.SurroundColors=new[]{Color.Transparent};g.FillPath(glow,p);
                    }
                }
            }
            for(int i=0;i<(board?80:390);i++){
                int x=rand.Next(w),y=rand.Next(h);float r=.35f+rand.Next(9)*.125f;
                if(i%12==0)Star(x,y,rand.Next(3,8),board?"fcfbff":i%4==0?"fff5be":"c6fcff");
                else E(x,y,r,r,board?"f1f2ff":i%2==0?"d2befc":"fbfff9");
            }
            if(board){
                OrbitPlanet(27,534,16,true);OrbitPlanet(375,509,12,false);
            }else{
                OrbitPlanet(room?225:365,room?98:151,room?56:46,true);
                OrbitPlanet(room?72:49,room?132:185,room?30:26,false);
                OrbitPlanet(room?380:402,room?72:569,room?14:21,false);
                if(!room)OrbitPlanet(35,481,34,true);
                int ground=room?201:707;
                E(225,ground+148,370,161,"efdcff");
                E(225,ground+158,370,164,"b4a5e7");
                if(room)R(-2,ground+80,454,345,4,"b4a5e7");
                for(int i=0;i<29;i++){
                    int x=rand.Next(w),y=rand.Next(ground+34,h);float r=rand.Next(5,25);
                    E(x,y+2,r,r*.36f,"dac7fe");E(x,y,r,r*.36f,"978dd5");
                    E(x,y+1,r*.8f,r*.22f,"a39add");
                }
                if(room){
                    E(225,411,202,144,"7970ba");E(225,404,202,144,"eae4ff");
                    E(225,404,193,136,"8882cf");E(225,404,184,127,"a199e1");
                    for(int i=0;i<24;i++)E(225+188*(float)Math.Cos(i*Math.PI/12),404+131*(float)Math.Sin(i*Math.PI/12),3,3,"fff4bc");
                    Star(225,404,40,"beb8ef");Star(254,379,10,"d9d3ff");
                    // Small launch pad with a porthole and coral fins.
                    E(366,206,49,10,"7466ad");
                    R(325,191,82,14,7,"9ab9fe");R(330,191,72,6,3,"d4fbff");
                }
            }
            b.Save("Assets/Resources/"+id+".png",ImageFormat.Png);
            using(var thumb=new Bitmap(b,w,h))thumb.Save("Library/"+id+".png",ImageFormat.Png);
        }
    }
    static void RocketArt(){
        using(var b=new Bitmap(224,280))
        using(g=Graphics.FromImage(b)){
            g.SmoothingMode=SmoothingMode.AntiAlias;
            g.ScaleTransform(3,3);g.TranslateTransform(-329,-100);
            E(345,168,10,20,"ed6081");E(387,168,10,20,"ed6081");
                    E(366,148,23,41,"fff4eb");E(366,110,6,6,"ff7c82");
                    R(346,178,40,10,5,"ff835f");
                    E(366,141,15,15,"614e99");E(366,141,11,11,"4dbfe2");E(362,137,4,4,"d3ffff");
            b.Save("Assets/Resources/SpaceRocket.png",ImageFormat.Png);
        }
    }
    static void Main(string[] args){
        if(args.Length>0&&args[0]=="space"){RocketArt();Galaxy("Space",450,800);Galaxy("SpaceRoom",450,600);Galaxy("SpaceBowl",402,555);return;}
        if(args.Length>0&&args[0]=="whale"){Whale();return;}
        if(args.Length>0&&args[0]=="picnic"){Picnic();return;}
        if(args.Length>0&&args[0]=="ocean"){OceanArt();return;}
        if(args.Length>0&&args[0]=="camp"){CampArt();return;}
        if(args.Length>0&&args[0]=="garden"){Garden();Picnic();return;}
        using(var b=new Bitmap(1350,1800))
        using(g=Graphics.FromImage(b)){
            g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(3,3);
            g.Clear(C("ffebc8"));
            for(int i=0;i<450;i+=30)R(i,0,14,200,1,"ffe0b0");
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
            b.Save("Assets/Resources/HamRoom.png",ImageFormat.Png);
            using(var thumb=new Bitmap(b,450,600))thumb.Save("Library/RoomPreview.png",ImageFormat.Png);
        }
    }
}
