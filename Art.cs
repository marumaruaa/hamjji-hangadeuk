using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
class Art {
 static Graphics g;
 static Color C(string c){return ColorTranslator.FromHtml("#"+c);}
 const string ink="593331",pink="ff9993",cream="fff9e8";
 static void E(float x,float y,float a,float b,string c,float w=0){
 var r=new RectangleF(x-a,y-b,2*a,2*b);
 using(var brush=new LinearGradientBrush(new PointF(0,y-b-2),new PointF(0,y+b+2),ControlPaintLight(C(c)),C(c)))g.FillEllipse(brush,r);
 if(w>0)using(var p=new Pen(C(ink),w))g.DrawEllipse(p,r);
 }
 static Color ControlPaintLight(Color c){return Color.FromArgb(c.R+(255-c.R)/5,c.G+(255-c.G)/5,c.B+(255-c.B)/5);}
 static void L(float x,float y,float a,float b,string c,float w){
 using(var p=new Pen(C(c),w)){p.StartCap=p.EndCap=LineCap.Round;g.DrawLine(p,x,y,a,b);}
 }
 // Hand-lettered title. Coordinates are local to each syllable.
 static Pen pen;
 static void Stroke(params int[] xy){
    Point[] points=new Point[xy.Length/2];
    for(int i=0;i<points.Length;i++)points[i]=new Point(xy[2*i],xy[2*i+1]);
    g.DrawLines(pen,points);
 }
 static void Letter(int i){
    if(i==0||i==3){
        Stroke(7,1,11,1);Stroke(2,6,16,6);
        g.DrawEllipse(pen,4,10,10,8);
        if(i==0){
            Stroke(21,2,21,18);Stroke(29,1,29,19);Stroke(21,10,29,10);
            Stroke(6,23,29,23,29,32,6,32,6,23,10,23);
        }else{
            Stroke(24,1,24,22);Stroke(24,11,30,11);
            Stroke(6,23,6,31,26,31);
        }
    }else if(i==1){
        for(int j=0;j<=11;j+=11){
            Stroke(1+j,6,10+j,6);Stroke(6+j,6,6+j,16,1+j,25);
            Stroke(6+j,16,10+j,23);
        }
        Stroke(28,2,28,31);
    }else if(i==2||i==4){
        Stroke(2,6,14,6,14,14,10,21,3,26);
        Stroke(23,2,23,31);Stroke(23,15,30,15);
    }else{
        Stroke(25,2,5,2,5,11,25,11);
        Stroke(1,17,29,17);Stroke(5,23,25,23,25,32);
    }
 }
 static void Title(){
    using(var bmp=new Bitmap(1040,208)){
        g=Graphics.FromImage(bmp);g.SmoothingMode=SmoothingMode.AntiAlias;
        for(int pass=0;pass<3;pass++)for(int i=0;i<6;i++){
            g.ResetTransform();g.ScaleTransform(4,4);
            g.TranslateTransform(30+38*i+(i>=3?10:0),24+(i%3==1?-2:1)+(pass==0?2:0));
            g.RotateTransform(new float[]{-6,3,5,-4,1,6}[i]);g.TranslateTransform(-15,-16);
            using(pen=new Pen(C(pass==0?"db905d":pass==1?"fffaf0":i<3?"a25236":"e56159"),pass==0?11:pass==1?10:4.6f)){
                pen.StartCap=pen.EndCap=LineCap.Round;pen.LineJoin=LineJoin.Round;
                Letter(i);
            }
        }
        g.Dispose();bmp.Save("Assets/Resources/Title.png",ImageFormat.Png);
    }
 }
 static void Body(int n,string fur,bool back=false){
    float w=new int[]{54,46,60,58,56,60,58,58,56,59,60}[n];
    float h=new int[]{53,59,48,53,55,50,54,53,56,52,52}[n];
    float pear=new int[]{0,7,4,6,0,9,9,11,0,4,7}[n];
    float cheek=new int[]{0,0,6,4,0,7,1,0,0,1,4}[n];
    PointF[] outline=new PointF[120];
    for(int j=0;j<outline.Length;j++){
        double a=j*2*Math.PI/outline.Length;
        float x=(float)Math.Cos(a),y=(float)Math.Sin(a);
        float bulge=cheek*(float)Math.Exp(-Math.Pow((y-.28)/.32,2));
        outline[j]=new PointF(64+x*(w+pear*y+bulge-cheek*.68f),66+h*y);
    }
    using(var brush=new LinearGradientBrush(new PointF(0,66-h-2),new PointF(0,66+h+2),ControlPaintLight(C(fur)),C(fur)))
    using(var border=new Pen(C(ink),4)){
        g.FillPolygon(brush,outline);g.DrawPolygon(border,outline);
    }
    if(back)return;
    E(64,83,w-10,n==1?39:Math.Min(36,h-19),cream);
    E(64,65,22,30,cream);
 }
 static void Soccer(){
    using(var bmp=new Bitmap(256,256))
    using(var canvas=Graphics.FromImage(bmp))
    using(var dark=new SolidBrush(C("302936")))
    using(var seam=new Pen(dark,6))
    using(var edge=new Pen(dark,14)){
        canvas.SmoothingMode=SmoothingMode.AntiAlias;
        canvas.TranslateTransform(128,128);
        canvas.FillEllipse(Brushes.White,-118,-118,236,236);
        using(var path=new GraphicsPath()){
            path.AddEllipse(-118,-118,236,236);
            canvas.SetClip(path);
        }
        canvas.FillPolygon(dark,new Point[]{new Point(0,-48),new Point(46,-15),new Point(28,39),new Point(-28,39),new Point(-46,-15)});
        for(int i=0;i<5;i++){
            canvas.DrawLine(seam,0,-47,0,-90);
            canvas.FillPolygon(dark,new Point[]{new Point(0,-79),new Point(43,-101),new Point(40,-128),new Point(-40,-128),new Point(-43,-101)});
            canvas.RotateTransform(72);
        }
        canvas.ResetClip();
        canvas.DrawEllipse(edge,-118,-118,236,236);
        bmp.Save("Assets/Resources/Soccer.png",ImageFormat.Png);
    }
 }
 static readonly string[] poses={"","Half","Blink","Happy","Cry"};
 static readonly string[] colors="ffbb55 fff4e1 a3accc f99287 a3d5ae c78e65 b597e6 ffa334 6996ce 95e1df ffd16b".Split();
 static void Motion(){
    // Eight poses per gesture. Pad each tile so mipmaps cannot sample a neighbour.
    const int tile=192;
    foreach(int n in new[]{0,1,2,3,4,5,7,8,9}){
        bool single=n==2||n==5;
        using(var sheet=new Bitmap(single?tile:8*tile,single?tile:5*tile))
        using(var canvas=Graphics.FromImage(sheet)){
            for(int row=0;row<(single?1:5);row++)
            for(int col=0;col<(single?1:8);col++){
                using(var cell=new Bitmap(tile,tile)){
                    g=Graphics.FromImage(cell);g.SmoothingMode=SmoothingMode.AntiAlias;
                    g.TranslateTransform(8,8);g.ScaleTransform(176f/128,176f/128);
                    Draw(n,poses[row],single?1:col/7f);
                    g.Dispose();canvas.DrawImageUnscaled(cell,col*tile,row*tile);
                }
            }
            sheet.Save("Assets/Resources/gesture"+n+".png",ImageFormat.Png);
        }
    }
 }
 static void WalkingPet(int n,bool rear,int frame){
    string f=colors[n];
    int step=new[]{0,1,0,-1}[frame],bounce=frame%2;
    int ear=new int[]{14,17,14,18,16,14,18,15,17,16,18}[n];
    int tall=n==1?21:ear;
    foreach(int d in new[]{-1,1}){
        int x=rear?64+d*(n==1?28:35):d<0?43:86;
        int y=(n==1?26:28)+bounce;
        E(x,y,ear,tall,n==1&&d>0?"da9963":f,4);
        if(!rear)E(x,y,ear-7,tall-7,pink);
    }
    if(rear)Body(n,f,true);
    else{
        E(64,70,n==1?47:53,n==1?50:46,f,4);
        E(87,84,n==1?25:30,28,cream);
        if(n==1)E(85,59,18,22,"da9963");
        if(n==4)E(92,57,17,16,"96627b");
        E(109,73,12,12,cream,3);
        E(101,73,12,13,cream);
        E(119,67,5,4,ink);
        L(116,73,111,76,ink,3);
        if(n==4)E(75,81,22,19,"ffedc8",2);
        E(75,76,n==3?15:10,n==3?8:5,n==3?"ff7185":pink);
        if(n==5)L(85,59,98,59,ink,5);
        else {E(92,58,6,7,ink);E(91,55,2,2,"ffffff");}
        if(n==6)using(var p=new Pen(C("442e42"),4)){
            g.DrawEllipse(p,78,43,29,30);g.DrawLine(p,78,55,49,44);
        }
        E(86+step*5,94-bounce*3,9,7,cream,3);
    }
    if(n==2||n==5)for(int i=-1;i<=1;i++)
        L(55+i*12,29,53+i*12,43-Math.Abs(i)*4,"695065",6);
    if(rear&&(n==1||n==4||n==6))E(64,65,12,24,n==1?"e8ba8e":n==4?"86b397":"9a7acb");
    if(n==8)foreach(int d in new[]{-1,1}){
        int x=(rear?64:46)+d*(rear?45:27);
        for(int j=0;j<4;j++)E(x,49+j*13,12,11,"daeeff",2);
        E(x-d*6,68,10,24,"daeeff");
    }
    if(n==9){
        foreach(int d in new[]{-1,1}){
            if(!rear&&d>0)continue;
            for(int j=0;j<3;j++)E((rear?64:61)+d*(37-j*6),60+j*9+step*6,14,8,"ffffff",2);
        }
        foreach(string c in new[]{ink,"ffda54","fffac1"})
            using(var p=new Pen(C(c),c==ink?10:c=="ffda54"?6:2))g.DrawEllipse(p,39,8,50,15);
    }
    if(n==0){
        L(64,27,64+step*4,13,"537736",5);
        E(53+step*4,12,11,7,"96cd54",3);E(75+step*4,11,12,7,"70bc56",3);
    }
    if(n==2){
        var tuft=new[]{new Point(47,25),new Point(40,7),new Point(57,14),new Point(68,5),new Point(72,25)};
        using(var b=new SolidBrush(C(f)))g.FillPolygon(b,tuft);
        using(var p=new Pen(C(ink),4))g.DrawLines(p,tuft);
    }
    if(n==7){
        int x=rear?40:53;
        E(x-12,25+step*3,14,12,"ed3154",3);E(x+12,25-step*3,14,12,"ed3154",3);
        E(x,25,8,8,"ffcf50",3);
    }
    if(n==10){
        Point[] pts={new Point(42,32),new Point(34,7),new Point(52,16),new Point(64,4),new Point(76,16),new Point(94,7),new Point(86,32)};
        g.FillPolygon(Brushes.Gold,pts);using(var p=new Pen(C(ink),3))g.DrawPolygon(p,pts);
        L(44,28,84,28,"ff9c25",5);E(64,22,6,7,"ed375b",3);
    }
    foreach(int d in new[]{-1,1})
        E(64+d*(rear?23:23+step*8),115-4*Math.Max(0,d*step),10,6,"ffbbb0",3);
    E(rear?64+step*4:14,rear?90+bounce*3:85+step*4,10,9,cream,3);
 }
 static void WalkSheet(){
    using(var sheet=new Bitmap(1280,1760))
    using(g=Graphics.FromImage(sheet)){
        g.SmoothingMode=SmoothingMode.AntiAlias;
        for(int n=0;n<11;n++)for(int col=0;col<8;col++){
            g.ResetTransform();g.TranslateTransform(8+col*160,8+n*160);
            g.ScaleTransform(144f/128,144f/128);
            WalkingPet(n,col>=4,col%4);
        }
        sheet.Save("Assets/Resources/RoomWalk.png",ImageFormat.Png);
    }
 }
 static void DrawVisitor(string pose,string tint=null){
    const string mint="82e4c5",eye="342539";
    foreach(int d in new[]{-1,1}){
        L(64+d*20,34,64+d*32,10,ink,4);
        E(64+d*32,11,8,8,"ffd15e",3.6f);
        E(62+d*32,9,2.6f,2.6f,"fffad9");
        E(64+d*15,116,10,7,"9b8cde",3.5f);
    }
    E(64,96,26,22,"aa99ec",4);
    E(64,88,29,11,"f8f0ff",3.5f);
    E(64,104,6,6,"ffda60",2.5f);
    foreach(int d in new[]{-1,1})E(64+d*28,98,8,8,tint??mint,3.5f);
    using(var path=new GraphicsPath()){
        path.AddBezier(64,19,96,19,115,34,115,54);
        path.AddBezier(115,54,115,75,87,90,64,90);
        path.AddBezier(64,90,41,90,13,75,13,54);
        path.AddBezier(13,54,13,34,32,19,64,19);
        path.CloseFigure();
        using(var fill=new LinearGradientBrush(new Point(64,18),new Point(64,92),tint==null?C("b4f7d0"):ControlPaintLight(C(tint)),C(tint??mint)))g.FillPath(fill,path);
        using(var line=new Pen(C(ink),4))g.DrawPath(line,path);
    }
    E(47,29,5,2.6f,"eaffef");E(57,27,2,2,"eaffef");
    foreach(int d in new[]{-1,1}){
        int x=64+d*25;
        E(64+d*34,68,8,4,pink);
        if(pose=="Happy"){
            L(x+d*7,46,x-d*5,53,eye,4.5f);
            L(x-d*5,53,x+d*7,59,eye,4.5f);
        }else if(pose=="Blink"){
            L(x-8,54,x,57,eye,4);L(x,57,x+8,54,eye,4);
        }else{
            var state=g.Save();
            g.TranslateTransform(x,53);g.RotateTransform(25*d);
            E(0,0,9,13,eye);E(-2,-5,3.5f,3.5f,"ffffff");E(3,5,1.7f,1.7f,"b9eaff");
            g.Restore(state);
        }
    }
    using(var smile=new Pen(C(ink),3.5f)){
        smile.StartCap=smile.EndCap=LineCap.Round;
        g.DrawBezier(smile,58,65,60,71,68,71,70,65);
    }
 }
 static void AlienCast(){
    string[] hues={"ff99b6","ffda6e","82caff"};
    for(int i=0;i<hues.Length;i++){
        using(var bmp=new Bitmap(192,192))
        using(var canvas=Graphics.FromImage(bmp)){
            g=canvas;g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(1.5f,1.5f);
            DrawVisitor(i==1?"Happy":"",hues[i]);
            bmp.Save("Assets/Resources/SpaceGuest"+i+".png",ImageFormat.Png);
        }
    }
    foreach(string pose in new[]{"","Blink","Happy"}){
        using(var bmp=new Bitmap(384,384))
        using(var canvas=Graphics.FromImage(bmp)){
            g=canvas;g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(3,3);
            DrawVisitor(pose);
            bmp.Save("Assets/Resources/AlienHam"+pose+".png",ImageFormat.Png);
        }
    }
 }
 static void Main(string[] args){
 if(args.Length>0&&args[0]=="alien"){AlienCast();return;}
 if(args.Length==0||args[0]=="cast")AlienCast();
 if(args.Length>0&&args[0]=="walk"){WalkSheet();return;}
 if(args.Length>0&&args[0]=="motion"){Motion();return;}
 bool cryOnly=args.Length>0 && args[0]=="cry";
 bool cast=args.Length>0 && args[0]=="cast";
 if(!cryOnly&&!cast)Soccer();
 if(args.Length>0 && args[0]=="soccer")return;
 if(!cryOnly&&!cast)Title();
 if(args.Length>0 && args[0]=="title")return;
 foreach(string pose in cryOnly?new[]{"Cry"}:poses)
 for(int n=0;n<colors.Length+(pose==""&&!cast?1:0);n++)using(var bmp=new Bitmap(384,384)){
 g=Graphics.FromImage(bmp);g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(3,3);
 Draw(n,pose,0);
 g.Dispose();bmp.Save("Assets/Resources/h"+n+pose+".png",ImageFormat.Png);
 }
 if(!cryOnly){Motion();WalkSheet();}
 }
 static void Draw(int n,string pose,float t){
 if(n==colors.Length){
 g.TranslateTransform(64,64);g.RotateTransform(28);
 E(0,0,36,56,"614345",7);E(0,0,16,55,"ffe3ae");L(0,-44,0,48,ink,7);
 }else{
 string f=colors[n];
 foreach(int d in new[]{-1,1}){
 int ear=new int[]{14,17,14,18,16,14,18,15,17,16,18}[n];
 int ex=64+d*new int[]{37,30,44,37,35,41,34,33,37,39,38}[n];
 int ey=new int[]{30,23,34,25,23,29,23,22,24,27,26}[n];
 int tall=n==1?20:ear;
 float lift=n==1?t:0;
 E(ex+d*5*lift,ey-lift,ear-4*lift,tall,n==1&&d<0?"da9963":f,4);E(ex+d*5*lift,ey-lift,ear-7-4*lift,tall-7,pink);
 }
 Body(n,f);
 if(n==0){
    var state=g.Save();g.TranslateTransform(64,20+5*t);g.RotateTransform(22*t);g.TranslateTransform(-64,-20);
    L(64,20,64,10,"537736",5);
    E(53,11,11,7,"96cd54",3);E(75,9,12,7,"70bc56",3);
    g.Restore(state);
 }
 if(n==1)E(39,52,17,21,"da9963");
 if(n==4)foreach(int d in new[]{-1,1}){
    E(64+29*d,51,16,16,"96627b");
    E(64+(31+2*t)*d,82-t,20+3*t,17+2*t,"ffedc8",2);
 }
 if(n==8)foreach(int d in new[]{-1,1}){
    for(int i=0;i<4;i++)E(64+d*(49-Math.Abs(i-1)*4),54+i*13,11,12,"daeeff",2);
    E(64+d*38,72,16,25,cream);
    E(64+d*(14+3*t),30+4*t,12+2*t,12-3*t,"daeeff",2);
    E(64,24+8*t,13+4*t,12-5*t,"daeeff",2);
    E(64,29+4*t,17+3*t,8-3*t,"daeeff");
 }
 if(n==2){
    Point[] tuft={new Point(49,23),new Point(43,7),new Point(60,14),new Point(71,4),new Point(74,21)};
    using(var brush=new SolidBrush(C(f)))g.FillPolygon(brush,tuft);
    using(var line=new Pen(C(ink),4))g.DrawLines(line,tuft);
 }
 if(n==2)for(int i=-1;i<=1;i++)L(64+i*14,26,64+i*12,i==0?42:36,"554665",8);
 if(n==5)for(int i=-1;i<=1;i++)L(64+i*10,18,64+i*9,i==0?33:28,"695065",5);
 if(n==9){
    foreach(int d in new[]{-1,1}){
        var state=g.Save();g.TranslateTransform(64+d*40,88);g.RotateTransform(-d*38*t);g.TranslateTransform(-64-d*40,-88);
        for(int i=0;i<3;i++)E(64+d*(51-i*4),80+i*8,9,7,"ffffff",2);
        E(64+d*42,85,9,11,"ffffff");
        g.Restore(state);
    }
    foreach(string color in new[]{ink,"ffda54","fffac1"})
        using(var ring=new Pen(C(color),color==ink?10:color=="ffda54"?6:2))g.DrawEllipse(ring,39,7,50,16);
 }
 foreach(int d in new[]{-1,1}){
 float x=64+d*24;
 if(pose=="Happy"){
    L(x+7*d,52,x-6*d,59,"3c2225",5);
    L(x-6*d,59,x+7*d,65,"3c2225",5);
 }else if(pose=="Cry"){
    L(x-5*d,49,x+3*d,52,ink,3);
 }else if(pose=="Blink"){
    L(x-6,59,x,61,"3c2225",4);
    L(x,61,x+6,59,"3c2225",4);
 }else if(pose=="Half"){
    E(x,60,6,4,"3c2225");E(x-1,59,1.5f,1.5f,"ffffff");
 }else if(n==2&&d>0&&t==0){
    L(x+7,53,x-6,59,ink,5);L(x-6,59,x+7,64,ink,5);
 }else if(n==5&&t==0){
    E(x,62,5,4,ink);L(x-8,58,x+8,58,ink,4);
 }else{
    E(x,59,n==0?5:6,n==0?5:8,"3c2225");E(x-1,56,2,2,"ffffff");
    if(n==10)L(x-6*d,48,x+5*d,44,ink,4);
 }
 if(n==3){
    E(64+d*34,75,14+4*t,8+3*t,t>.45f?"ff415f":"ff7185");
    for(int j=-1;j<=1;j++)L(64+d*34+j*5,73,62+d*34+j*5,77,"ffddd1",2);
 }else E(64+d*(n==5||n==2?39:n==1?30:35),n==4?80:74,n==5||n==2?12:9,5,pink);
 E(64+d*(n==1?21:n==2?32:26),n==1?117:n==2?108:n==5?110:114,10,6,"ffbbb0",3);
 E(64+d*(n==3?9:n==7||n==10?18:14),n==3?85:n==7||n==2?91:95,8,7,cream,3);
 if(pose=="Cry"){
    foreach(int side in new[]{-1,1}){
        float tx=x+side*5;
        L(tx,59,tx,73,"3996ce",5);
        L(tx,60,tx,72,"87e6ff",3);
        E(tx,74,2.8f,3.5f,"68d6ff");
        E(tx-1,73,1,1.4f,"ffffff");
    }
    L(x-9,58,x+9,58,"44242a",5);
    L(64,74,64+d*6,78,ink,3);
 }else{
    L(64,72,64+d*5,76,ink,3);L(64+d*5,76,64+d*10,73,ink,3);
 }
 }
 E(64,69,5,3,ink);
 if(n==4){
    E(64,94-6*t,10,12-t,"b37442",3);L(64,85-5*t,64,103-7*t,"ffe49a",4);
 }
 if(n==6){
    using(var frame=new Pen(C("442e42"),4)){
        g.DrawEllipse(frame,23,42,34,34);g.DrawEllipse(frame,71,42,34,34);
        g.DrawArc(frame,56,55,16,12,180,180);
    }
 }
 if(n==7){
    var state=g.Save();g.TranslateTransform(86,24);g.RotateTransform(24*t);g.TranslateTransform(-86,-24);
    E(73,24,14,12,"ed3154",3);E(99,22,14,12,"ed3154",3);
    E(86,24,8,8,"ffcf50",3);E(69,19,5,3,"ffa5a5");
    g.Restore(state);
 }
 if(n==10){Point[] pts={new Point(42,32),new Point(34,7),new Point(52,16),new Point(64,3),new Point(76,16),new Point(94,7),new Point(86,32)};
 g.FillPolygon(Brushes.Gold,pts);using(var edge=new Pen(C(ink),3))g.DrawPolygon(edge,pts);
 L(44,28,84,28,"ff9c25",5);E(64,22,7,8,"ed375b",3);E(62,19,2,2,"ffffff");
 foreach(int d in new[]{-1,1})E(64+d*29,8,4,4,"fff599",2);}
 }
 }
}
