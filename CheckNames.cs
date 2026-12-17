using System;
using System.IO;
class CheckNames {
    static void Main(){
        var filter=new NicknameFilter(File.ReadAllText("Assets/Resources/NicknameRules.txt"));
        foreach(string row in File.ReadAllLines("NameCases.txt")){
            var pair=row.Split(new[]{' '},2);
            if((filter.Check(pair[1])==NicknameFilter.Result.Allowed)!=(pair[0]=="yes"))throw new Exception(row);
        }
        if(filter.Check(null)!=NicknameFilter.Result.Format)throw new Exception();
        Console.WriteLine("PASS nickname cases");
    }
}
