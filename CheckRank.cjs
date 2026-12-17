const assert=require("node:assert/strict"),fs=require("node:fs");
let row,posted=[];
class DataApi{
 async getProtectedItems(){return {data:{results:row?[structuredClone(row)]:[]}}}
 async setProtectedItem(p,u,item){assert.equal(item.writeLock,row?.writeLock);row={...structuredClone(item),writeLock:"lock"}}
}
class LeaderboardsApi{
 async addLeaderboardPlayerScore(p,b,u,item){posted.push([b,item.score])}
}
const mod={};
new Function("require","module",fs.readFileSync("Assets/Online/HamRank.js","utf8"))(()=>({DataApi,LeaderboardsApi}),mod);
const run=(op,extra)=>mod.exports({context:{playerId:"test"},params:{op,id:"a".repeat(32),nick:"햄찌",icon:0,mask:1,drops:4,score:3,...extra}});
(async()=>{
 for(const row of fs.readFileSync("NameCases.txt","utf8").trim().split(/\r?\n/)){
   const nick=row.slice(row.indexOf(" ")+1);
   if(row.startsWith("yes "))assert.equal((await run("save",{nick})).nick,nick);
   else for(const op of ["save","start"])await assert.rejects(run(op,{nick}),/Invalid profile/);
 }
 row.value.profile={nick:"admin",mask:7,icon:2};
 assert.deepEqual(await run("load",{nick:"Ham1234"}),{nick:"Ham1234",mask:7,icon:2});
 for(const nick of ["ハムちゃん","まる太郎","ハッピー77","CozyHam10","햄찌"]){
   assert.equal((await run("save",{nick})).nick,nick);
 }
 for(const nick of ["a","<b>","12345678901"," "])await assert.rejects(run("save",{nick}));
 assert.equal((await run("load")).nick,"햄찌");
 await assert.rejects(run("save",{icon:2}));
 await assert.rejects(run("finish"));
 await run("start");
 await assert.rejects(run("finish",{nick:"A1dmin"}),/Invalid profile/);
 assert.deepEqual(posted,[]);
 for(const v of [{id:"b"},{score:-1},{score:99999},{drops:999},{score:1.5}])await assert.rejects(run("finish",v));
 await run("finish");
 await assert.rejects(run("finish"));
 assert.deepEqual(posted,[["ham_all",3],["ham_week",3]]);
 console.log("PASS profile, locked icon, missing/wrong session, negative, excessive, fractional, both boards, replay");
})();
