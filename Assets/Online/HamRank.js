const {DataApi}=require("@unity-services/cloud-save-1.4");
const {LeaderboardsApi}=require("@unity-services/leaderboards-1.1");

module.exports=async ({params,context})=>{
    const {projectId,playerId,serviceToken}=context;
    const save=new DataApi({accessToken:serviceToken});
    const key="hamRank";
    const {op,id,nick,icon,mask,score,drops}=params;
    const now=Date.now();
    const {data}=await save.getProtectedItems(projectId,playerId,[key]);
    const row=data.results.find(x=>x.key===key);
    const state=row?row.value:{};
    if(op==="load"&&state.profile)return state.profile;
    if(!/^[가-힣a-zA-Z0-9]{2,10}$/.test(nick)||!Number.isInteger(icon)||icon<0||icon>10||
        !Number.isInteger(mask)||mask<1||mask>2047||!(mask&(1<<icon)))throw Error("Invalid profile");
    state.profile={nick,icon,mask:mask|1|(state.profile?.mask||0)};
    if(op==="start"){
        if(!/^[a-f0-9]{32}$/.test(id))throw Error("Invalid id");
        state.run={id,at:now};
    }else if(op==="finish"){
        if(!state.run||state.run.id!==id)throw Error("Unknown run");
        const elapsed=now-state.run.at;
        if(!Number.isSafeInteger(drops)||drops<2||drops>8+elapsed/450||
           !Number.isSafeInteger(score)||score<1||score>69*(drops-1))throw Error("Invalid result");
        delete state.run;
    }else if(op!=="save"&&op!=="load")throw Error("Invalid operation");
    const item={key,value:state};
    if(row)item.writeLock=row.writeLock;
    await save.setProtectedItem(projectId,playerId,item);
    if(op==="finish"){
        const api=new LeaderboardsApi({accessToken:serviceToken});
        await Promise.all(["ham_all","ham_week"].map(board=>
            api.addLeaderboardPlayerScore(projectId,board,playerId,{score,metadata:{nick,icon}})));
    }
    return state.profile;
};
module.exports.params={op:"String",id:"String",nick:"String",icon:"Numeric",mask:"Numeric",score:"Numeric",drops:"Numeric"};
