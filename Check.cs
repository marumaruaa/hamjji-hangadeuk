using System;
class Check {
 static void Require(bool ok,[System.Runtime.CompilerServices.CallerLineNumber]int line=0){
    if(!ok){Console.WriteLine("FAIL line "+line);Environment.Exit(1);}
 }
 static void Drop(Bowl b,int k){ b.Drop(k,225);for(int i=0;i<160;i++)b.Step(); }
 static float Pressure(int k){
    var b=new Bowl();
    var baseBall=new Bowl.Ball(0,225,673);
    b.balls.Add(baseBall);
    b.balls.Add(new Bowl.Ball(k,225,656-Bowl.HalfHeight(k)));
    for(int i=0;i<80;i++)b.Step();
    float value=baseBall.pressure;
    Require(value>0 && baseBall.squash<=.13f);
    Require(baseBall.Eyes==Bowl.Ball.Face.Cry);
    Require(b.balls[1].Eyes!=Bowl.Ball.Face.Cry);
    b.balls.RemoveAt(1);
    for(int i=0;i<90;i++)b.Step();
    Require(baseBall.squash<.002f && baseBall.Eyes!=Bowl.Ball.Face.Cry);
    return value;
 }
 static void Main(){
 float light=Pressure(1),heavy=Pressure(10);
 Console.WriteLine("pressure low {0}, high {1}",light,heavy);
 Require(heavy>light);
 var shape=new Bowl();
 var egg=new Bowl.Ball(1,225,400);
 shape.balls.Add(egg);
 shape.balls.Add(new Bowl.Ball(1,265,400));
 shape.Step();Require(shape.balls.Count==2);
 egg.angle=90;shape.Step();Require(shape.balls.Count==1);
 var rolling=new Bowl();
 var slider=new Bowl.Ball(2,225,666){vx=150,vy=250};
 rolling.balls.Add(slider);rolling.Step();
 Require(slider.spin>0 && slider.squash>0);
 float spin=slider.spin;
 slider.y=300;rolling.Step();
 Require(slider.angle>0&&slider.spin>0&&slider.spin<spin);
 Console.WriteLine("PASS rotated collision, friction, inertia, compression and recovery");
 var board=new Bowl();
 board.balls.Add(new Bowl.Ball(0,100,650){age=1});
 board.balls.Add(new Bowl.Ball(2,100,605){age=1});
 int[] scores={0,29,30,99,100,249,250};
 int[] assist={70,70,45,45,20,20,0};
 for(int s=0;s<scores.Length;s++){
    board.score=scores[s];
    var counts=new int[Bowl.Seed+1];
    for(int seed=0;seed<Bowl.SeedRollCount;seed++)
    for(int bonus=0;bonus<100;bonus++)
    for(int pick=0;pick<12;pick++)counts[board.PickDrop(seed,bonus,pick,1)]++;
    Require(counts[Bowl.Seed]==1200);
    for(int k=0;k<4;k++)Require(counts[k]==499*((100-assist[s])*3+(k==2?12*assist[s]:0)));
 }
 Require(new Bowl().PickDrop(99,0,0,1)==1);
 Console.WriteLine("PASS score thresholds, accessible matches, opening fallback and 0.2% seeds");
 Require(Bowl.MaxLevel==10 && Bowl.Seed==11);
 for(int i=0;i<Bowl.MaxLevel;i++){
 Require(Bowl.Size[i]<Bowl.Size[i+1]);
 foreach(int k in new[]{i,Bowl.Seed}){
 var b=new Bowl();Drop(b,i);Drop(b,k);
 Require(b.balls.Count==1&&b.balls[0].level==i+1&&b.score>0);
 }}
 var c=new Bowl();
 // The upright second stage is narrower than the original circle.
 c.balls.Add(new Bowl.Ball(1,190,656));
 c.balls.Add(new Bowl.Ball(0,225,673));
 c.balls.Add(new Bowl.Ball(0,225,639));
 c.Step();
 Require(c.balls[0].Eyes==Bowl.Ball.Face.Happy);
 for(int i=0;i<80;i++)c.Step();
 Require(c.balls[0].Eyes==Bowl.Ball.Face.Open);
 bool blink=false,half=false;
 for(int i=0;i<480;i++){
    c.Step();
    blink|=c.balls[0].Eyes==Bowl.Ball.Face.Blink;
    half|=c.balls[0].Eyes==Bowl.Ball.Face.Half;
 }
 Require(blink&&half);
 var seedTest=new Bowl();Drop(seedTest,Bowl.Seed);
 for(int i=0;i<500;i++){seedTest.Step();Require(seedTest.balls[0].Eyes==Bowl.Ball.Face.Open);}
 Console.WriteLine("PASS happy, open, half, blink, seed");
 Require(c.combo==2&&c.balls[0].level==2&&c.score==5);
 foreach(int offset in new[]{-10,0,10}){
    var sim=new Bowl(); Drop(sim,3);sim.Drop(0,225+offset);
    for(int i=0;i<360;i++){
        var moving=sim.balls[1];
        float last=moving.visualX;
        sim.Step();
        Require(moving.prevX==last && Math.Abs(moving.x-moving.visualX)<=4.01f);
    }
    var top=sim.balls[1];
    Console.WriteLine("offset {0}, final x {1}, y {2}",offset,top.x,top.y);
    Require(top.y>670 && Math.Abs(top.x-225)>30);
    if(offset!=0)Require(Math.Sign(top.x-225)==Math.Sign(offset));
 }
 // A wall correction must not reverse a ball that's already travelling inward.
 var wall=new Bowl();
 wall.balls.Add(new Bowl.Ball(0,40,673){vx=30});
 wall.Step();
 Require(wall.balls[0].vx>0);
 var d=new Bowl();Drop(d,Bowl.MaxLevel);Drop(d,Bowl.Seed);
 Require(d.balls.Count==1&&d.balls[0].level==Bowl.MaxLevel);
 int before=d.score;
 Drop(d,Bowl.MaxLevel);
 Require(d.balls.Count==0&&d.score==before+66&&!d.Over);
 var chain=new Bowl();
 chain.balls.Add(new Bowl.Ball(10,225,550));
 chain.balls.Add(new Bowl.Ball(10,225,340));
 chain.balls.Add(new Bowl.Ball(0,225,180));
 chain.balls.Add(new Bowl.Ball(0,225,673));
 for(int i=0;i<180;i++)chain.Step();
 Require(chain.balls.Count==1&&chain.balls[0].level==1&&chain.score==68);
 var full=new Bowl();
 for(int i=0;i<10&&!full.Over;i++)Drop(full,10-i%4);
 Require(full.Over);
 Console.WriteLine("PASS final pair removal, 66 points and cascade");
 Console.WriteLine("PASS growth, seed, combo, danger");
 }
}
