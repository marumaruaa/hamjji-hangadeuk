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
 static void Main(){
 var colors="ffbb55 fff4e1 a3accc f99287 a3d5ae c78e65 b597e6 ffa334 6996ce ffd446".Split();
 for(int n=0;n<=10;n++)using(var bmp=new Bitmap(384,384)){
 g=Graphics.FromImage(bmp);g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(3,3);
 if(n==10){
 g.TranslateTransform(64,64);g.RotateTransform(28);
 E(0,0,36,56,"614345",7);E(0,0,16,55,"ffe3ae");L(0,-44,0,48,ink,7);
 }else{
 string f=colors[n];
 foreach(int d in new[]{-1,1}){
 E(64+d*36,24,17,17,f,4);E(64+d*36,24,10,10,pink);
 }
 E(64,66,57,54,f,4);
 E(64,83,48,36,cream);
 E(64,65,22,30,cream);
 if(n%3==1)foreach(int d in new[]{-1,1})E(64+29*d,51,16,16,n==1?"da9963":"96627b");
 if(n%3==2)for(int i=-1;i<=1;i++)L(64+i*10,18,64+i*9,i==0?33:28,"695065",5);
 foreach(int d in new[]{-1,1}){
 float x=64+d*24;
 E(x,59,6,8,"3c2225");E(x-1,56,2,2,"ffffff");
 E(64+d*35,74,9,5,pink);
 E(64+d*26,114,10,6,"ffbbb0",3);
 E(64+d*14,95,8,7,cream,3);
 L(64,72,64+d*5,76,ink,3);L(64+d*5,76,64+d*10,73,ink,3);
 }
 E(64,69,5,3,ink);
 if(n==3||n==6){E(34,25,10,8,"e34268",2);E(52,23,10,8,"e34268",2);E(43,24,6,6,"ffd563",2);}
 if(n>=7){Point[] pts={new Point(47,24),new Point(42,5),new Point(55,12),new Point(64,2),new Point(73,12),new Point(86,5),new Point(81,24)};
 g.FillPolygon(Brushes.Gold,pts);g.DrawPolygon(new Pen(C(ink),3),pts);E(64,16,4,4,"ff537c");}
 }
 g.Dispose();bmp.Save("Assets/Resources/h"+n+".png",ImageFormat.Png);
 }
 }
}
