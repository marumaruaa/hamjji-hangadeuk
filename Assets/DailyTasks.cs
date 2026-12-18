using System;

// The daily draw is independent of gameplay RNG. Each row tracks a different action.
[Serializable]
public sealed class DailyTasks {
    public enum Kind { Round, Pet, Merge, Score, MakeFive, MakeSeven }
    public int day,claimed;
    public Kind[] kind=new Kind[3];
    public int[] progress=new int[3];

    public static DailyTasks Draw(int day){
        var q=new DailyTasks{day=day};
        var rng=new Random(day);
        q.kind[0]=(Kind)rng.Next(3);
        do q.kind[1]=(Kind)rng.Next(2,5);while(q.kind[1]==q.kind[0]);
        do{
            int n=rng.Next(3);
            q.kind[2]=n==2?Kind.MakeSeven:(Kind)(n+2);
        }while(q.kind[2]==q.kind[0]||q.kind[2]==q.kind[1]);
        return q;
    }
    public int Goal(int i){
        switch(kind[i]){
            case Kind.Pet: return 3;
            case Kind.Merge:return i==0?10:i==1?30:60;
            case Kind.Score:return i==1?500:1500;
            case Kind.MakeFive:return 3;
            default:return 1;
        }
    }
    public bool Record(Kind action,int value=1){
        int i=Array.IndexOf(kind,action);
        if(i<0||Done(i))return false;
        int next=action==Kind.Score?Math.Max(progress[i],value):progress[i]+1;
        if(next==progress[i])return false;
        progress[i]=Math.Min(next,Goal(i));
        return true;
    }
    public bool Done(int i)=>progress[i]>=Goal(i);
    public int Completed=>(Done(0)?1:0)+(Done(1)?1:0)+(Done(2)?1:0);
    public static int Reward(int i)=>i==0?20:i==1?30:50;
    public bool Claimed(int i)=>(claimed&(1<<i))!=0;
    public bool Ready(int i)=>!Claimed(i)&&(i==3?Completed==3:Done(i));
    public bool HasReward=>Ready(0)||Ready(1)||Ready(2)||Ready(3);
    public int Claim(int i){
        if(i<0||i>3||!Ready(i))return 0;
        claimed|=1<<i;
        return Reward(i);
    }
}
