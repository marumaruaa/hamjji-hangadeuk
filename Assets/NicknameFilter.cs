using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public sealed class NicknameFilter {
    public enum Result { Format, Blocked, Allowed }
    readonly HashSet<string> exact=new HashSet<string>(),allow=new HashSet<string>();
    readonly List<string> contains=new List<string>(),prefix=new List<string>();
    public NicknameFilter(string rules){
        foreach(string raw in rules.Split('\n')){
            string line=raw.Trim();
            if(line.Length==0||line.StartsWith("#"))continue;
            var parts=line.Split(new[]{' ','\t'},StringSplitOptions.RemoveEmptyEntries);
            for(int i=1;i<parts.Length;i++){
                string word=Fold(parts[i]);
                switch(parts[0]){
                    case "exact":exact.Add(word);break;
                    case "allow":allow.Add(word);break;
                    case "contains":contains.Add(word);break;
                    case "prefix":prefix.Add(word);break;
                    default:throw new ArgumentException("Unknown nickname rule: "+parts[0]);
                }
            }
        }
    }
    static string Fold(string name){
        var chars=name.ToLowerInvariant().ToCharArray();
        for(int i=0;i<chars.Length;i++)
            if(chars[i]>='ァ'&&chars[i]<='ヶ')chars[i]=(char)(chars[i]-96);
        return new string(chars);
    }
    bool Blocked(string s){
        if(exact.Contains(s))return true;
        foreach(var word in contains)if(s.Contains(word))return true;
        foreach(var word in prefix)if(s.StartsWith(word,StringComparison.Ordinal))return true;
        return false;
    }
    public Result Check(string name,bool pet=false){
        if(name==null||name.Length<(pet?1:2)||name.Length>(pet?8:10)||!Regex.IsMatch(name,@"\A[가-힣ぁ-ゖァ-ヺー々一-鿿A-Za-z0-9]+\z"))return Result.Format;
        string s=Fold(name);
        if(allow.Contains(s))return Result.Allowed;
        string stripped=Regex.Replace(s,"[0-9]","");
        string leet=s.Replace('0','o').Replace('1','i').Replace('3','e').Replace('4','a').Replace('5','s').Replace('7','t');
        return Blocked(s)||stripped!=s&&(Blocked(stripped)||Blocked(leet))?Result.Blocked:Result.Allowed;
    }
}
