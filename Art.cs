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
 static void Body(int n,string fur){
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
 static void Main(string[] args){
 bool cryOnly=args.Length>0 && args[0]=="cry";
 if(!cryOnly)Soccer();
 if(args.Length>0 && args[0]=="soccer")return;
 if(!cryOnly)Title();
 if(args.Length>0 && args[0]=="title")return;
 var colors="ffbb55 fff4e1 a3accc f99287 a3d5ae c78e65 b597e6 ffa334 6996ce ffd446 ffb9a8".Split();
 foreach(string pose in cryOnly?new[]{"Cry"}:new[]{"","Half","Blink","Happy","Cry"})
 for(int n=0;n<colors.Length+(pose==""?1:0);n++)using(var bmp=new Bitmap(384,384)){
 g=Graphics.FromImage(bmp);g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(3,3);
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
 E(ex,ey,ear,tall,n==1&&d<0?"da9963":f,4);E(ex,ey,ear-7,tall-7,pink);
 }
 Body(n,f);
 if(n==0){
    L(64,20,64,10,"537736",5);
    E(53,11,11,7,"96cd54",3);E(75,9,12,7,"70bc56",3);
 }
 if(n==1)E(39,52,17,21,"da9963");
 if(n==4||n==7)foreach(int d in new[]{-1,1})E(64+29*d,51,16,16,"96627b");
 if(n==2)for(int i=-1;i<=1;i++)L(64+i*14,26,64+i*12,i==0?42:36,"554665",8);
 if(n==5||n==8)for(int i=-1;i<=1;i++)L(64+i*10,18,64+i*9,i==0?33:28,"695065",5);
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
 }else{
    E(x,59,6,8,"3c2225");E(x-1,56,2,2,"ffffff");
 }
 E(64+d*(n==5||n==2?39:n==1?30:35),74,n==5||n==2?12:9,5,pink);
 E(64+d*(n==1?21:n==2?32:26),n==1?117:n==2?108:n==5?110:114,10,6,"ffbbb0",3);
 E(64+d*(n==7||n==10?18:14),n==7||n==2?91:95,8,7,cream,3);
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
 if(n==3||n==6){E(34,25,10,8,"e34268",2);E(52,23,10,8,"e34268",2);E(43,24,6,6,"ffd563",2);}
 if(n==10){
    foreach(int d in new[]{-1,1}){
        E(64+d*15,27,6,6,"fff2ac",2);
        E(64+d*10,32,6,6,"fff2ac",2);
    }
    E(64,31,9,9,"ffd04c",2);
    E(64,31,4,4,"ff7d8b");
 }
 if(n>=7&&n<10){Point[] pts={new Point(47,24),new Point(42,5),new Point(55,12),new Point(64,2),new Point(73,12),new Point(86,5),new Point(81,24)};
 g.FillPolygon(Brushes.Gold,pts);g.DrawPolygon(new Pen(C(ink),3),pts);E(64,16,4,4,"ff537c");}
 }
 g.Dispose();bmp.Save("Assets/Resources/h"+n+pose+".png",ImageFormat.Png);
 }
 }
}
