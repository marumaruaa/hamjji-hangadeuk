using System;
class Check {
 static void Require(bool ok){if(!ok)throw new Exception();}
 static void Drop(Bowl b,int k){ b.Drop(k,225);for(int i=0;i<160;i++)b.Step(); }
 static void Main(){
 var board=new Bowl();
 board.balls.Add(new Bowl.Ball(0,100,650){age=1});
 board.balls.Add(new Bowl.Ball(2,100,605){age=1});
 int[] scores={0,29,30,99,100,249,250};
 int[] assist={70,70,45,45,20,20,0};
 for(int s=0;s<scores.Length;s++){
    board.score=scores[s];
    var counts=new int[11];
    for(int seed=0;seed<Bowl.SeedRollCount;seed++)
    for(int bonus=0;bonus<100;bonus++)
    for(int pick=0;pick<12;pick++)counts[board.PickDrop(seed,bonus,pick,1)]++;
    Require(counts[10]==1200);
    for(int k=0;k<4;k++)Require(counts[k]==499*((100-assist[s])*3+(k==2?12*assist[s]:0)));
 }
 Require(new Bowl().PickDrop(99,0,0,1)==1);
 Console.WriteLine("PASS score thresholds, accessible matches, opening fallback and 0.2% seeds");
 for(int i=0;i<9;i++){
 Require(Bowl.Size[i]<Bowl.Size[i+1]);
 foreach(int k in new[]{i,10}){
 var b=new Bowl();Drop(b,i);Drop(b,k);
 Require(b.balls.Count==1&&b.balls[0].level==i+1&&b.score>0);
 }}
 var c=new Bowl();
 c.balls.Add(new Bowl.Ball(1,185,668));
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
 var d=new Bowl();for(int i=0;i<8;i++)Drop(d,9);
 Require(d.Over);
 Console.WriteLine("PASS growth, seed, combo, danger");
 }
}
