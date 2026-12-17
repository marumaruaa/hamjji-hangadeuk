const fs=require("node:fs");
const rules={contains:[],exact:[],prefix:[],allow:[]};
for(const raw of fs.readFileSync("Assets/Resources/NicknameRules.txt","utf8").split(/\r?\n/)){
    const line=raw.trim();
    if(!line||line.startsWith("#"))continue;
    const [type,...words]=line.split(/\s+/);
    if(!Object.hasOwn(rules,type)||!words.length)throw Error(line);
    for(const word of words)rules[type].push(word.toLowerCase().replace(/[ァ-ヶ]/g,c=>String.fromCharCode(c.charCodeAt(0)-96)));
}
const file="Assets/Online/HamRank.js",source=fs.readFileSync(file,"utf8");
const pattern=/^const nameRules=.*;$/m;
if(!pattern.test(source))throw Error("Missing nameRules in HamRank.js");
const result=source.replace(pattern,()=>"const nameRules="+JSON.stringify(rules)+";");
if(process.argv.includes("--check")){
    if(result!==source)throw Error("Run node SyncNames.cjs before deployment");
}else fs.writeFileSync(file,result);
