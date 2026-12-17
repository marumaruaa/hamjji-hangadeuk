// Run node Sound.cjs to render the original music and cues. All times in seconds.
const fs=require('node:fs'), dir='Assets/Resources/Sound/', sr=32000, tau=2*Math.PI
fs.mkdirSync(dir,{recursive:true})
let mix,seed=391
const rand=()=>((seed=Math.imul(seed,1664525)+1013904223>>>0)/2147483648-1)
const start=length=>mix=new Float32Array(Math.round(length*sr))
const hz=n=>440*2**((n-69)/12)
function voice(at,len,amp,fn,attack=.005){
  const pos=Math.round(at*sr)
  for(let i=0;i<len*sr;i++){
    let t=i/sr
    mix[(pos+i)%mix.length]+=amp*fn(t)*Math.min(1,t/attack,(len-t)/.025)
  }
}
function key(at,n,len,v,kind='felt'){
  const f=tau*hz(n), {sin,exp}=Math
  voice(at,len,v,t=>{
    const p=t*f
    if(kind==='bass')return exp(-3*t)*(sin(p)+.35*sin(2*p)+.14*sin(3*p))
    if(kind==='wood')return exp(-7*t)*sin(p)+.31*exp(-25*t)*sin(p*3.99)
    if(kind==='bell')return exp(-4*t)*sin(p)+.29*exp(-9*t)*sin(p*2.76)
    return exp(-2.8*t)*(.58*sin(p)+.42*sin(p*1.002)+.22*sin(2.001*p)+.085*sin(3*p))+.12*exp(-12*t)*sin(4.01*p)
  },kind==='wood'?.002:.009)
}
function render(name,level=.74){
  let peak=.001,sum=0
  for(const y of mix){peak=Math.max(peak,Math.abs(y));sum+=y*y}
  const b=Buffer.alloc(44+mix.length*2)
  b.write('RIFF');b.writeUInt32LE(b.length-8,4);b.write('WAVEfmt ',8)
  for(const [i,v] of [[16,16],[24,sr],[28,sr*2],[40,b.length-44]])b.writeUInt32LE(v,i)
  for(const [i,v] of [[20,1],[22,1],[32,2],[34,16]])b.writeUInt16LE(v,i)
  b.write('data',36)
  mix.forEach((y,i)=>b.writeInt16LE(Math.round(32767*y*level/peak),44+i*2))
  fs.writeFileSync(dir+name+'.wav',b)
  console.log(name,mix.length/sr,'sec, RMS',Math.round(20*Math.log10(level/peak*Math.sqrt(sum/mix.length))),'dB')
  return mix.map(y=>y*level/peak)
}
// Sunflower Café. C major with a secondary dominant and a borrowed minor IV.
const chords=[[48,55,59,64],[47,55,62,65],[45,52,60,64],[43,52,58,64],
 [41,53,57,64],[40,52,55,60],[38,53,57,60],[43,53,57,62],
 [48,52,59,62],[47,56,62,64],[45,52,55,60],[43,55,58,64],
 [41,53,57,60],[41,53,56,62],[48,55,57,64],[43,53,59,62]]
// Eighth notes, '-' rings out, '.' leaves a breath.
const tune=['E-G-A-GE','D--.G-ED','C-E-A-Cb','G---..GE','A-AG.E-D','E-G-C---','D-FA-G-F','D---.CDE',
 'G-E-D-G-','B--AG#--E','A-CbA-GE','G---..GE','F-A-Cb-A','Ab-F-D--.','E-G-C---','..D-G-ED']
const notes={C:72,D:74,E:76,F:77,G:79,A:81,B:83,H:84,X:80}
function music(play){
 const beat=60/(play?108:84), bars=play?32:16
 start(beat*bars*4)
 for(let j=0;j<bars;j++){
  const c=chords[j%16], at=j*4*beat
  const time=i=>at+beat*(i*.5+(i%2?.065:0))
  key(at,c[0],beat*1.8,.39,'bass')
  key(time(4),c[1]-12,beat*1.5,.27,'bass')
  for(let k=1;k<4;k++){
   key(at+(play?.29:.0)*beat+.027*k,c[k],1.32,.15)
   key(time(5)+.016*k,c[k],.67,.115,play?'wood':'felt')
  }
  let bar=tune[j%16].replaceAll('Cb','H').replaceAll('G#','X').replaceAll('Ab','X')
  if(j>=16)bar=['..EGH-GE','D-G-B--G','A-E-C-ED','E---....','..FAH-A-','G-E-C-EG','F-D-A-FD','G---....',
   'E-G-D-E-','X-B-E---','A-GE.C-E','G-.E..D-','F-A-G-F-','X-F-D---','C-E-G-A-','G---..DE'][j-16]
  for(let i=0;i<8;i++){
   if(notes[bar[i]]){
    let l=1;while(bar[i+l]==='-')l++
    key(time(i),notes[bar[i]]-(j>=16?12:0),.21+l*beat*.46,.35+.035*rand(),play&&j<16?'wood':'felt')
    if(i===0&&j%2===0||j>=16&&i===4)key(time(i)+.012,notes[bar[i]]+12,.85,.068,'bell')
   }
   if(play){
    if(i===0||i===4)voice(time(i),.2,.135,t=>Math.sin(tau*(85*t+1.4*(1-Math.exp(-36*t))))*Math.exp(-19*t))
    if(i===2||i===6)key(time(i),68,.08,.075,'wood')
    let last=0
    voice(time(i),.085,i%2?.037:.015,t=>{let a=rand(),d=a-last;last=a;return d*Math.exp(-43*t)})
   }
  }
 }
 // Wrap early reflections across the loop boundary.
 const dry=mix.slice()
 for(const [delay,level] of [[.043,.09],[.079,.067],[.128,.045],[.224,.035]])
  dry.forEach((x,i)=>mix[(i+Math.round(sr*delay))%mix.length]+=x*level)
 return render(play?'Play':'Cafe')
}
// A spring waltz in D major. All notes wrap into the next loop.
function garden(){
 const beat=60/108
 const harmony=[[50,57,61,66],[49,57,62,66],[47,54,59,62],[45,52,57,61],
 [43,50,59,62],[42,49,57,62],[40,52,55,59],[45,52,55,61]]
 const melody=[[74,78,81],[83,81,78],[76,78,74],[73,0,69],
 [71,74,79],[78,76,74],[71,76,79],[76,0,73],
 [78,81,86],[85,81,78],[83,81,78],[76,0,73],
 [74,79,83],[81,78,74],[76,79,76],[73,0,69]]
 start(beat*3*32)
 for(let bar=0;bar<32;bar++){
   const at=bar*beat*3,c=harmony[bar%8]
   key(at,c[0],beat*2.3,.28,'bass')
   for(let i=1;i<=3;i++){
     key(at+beat*i/2,c[i],beat*2,.15)
     if(bar>=16)key(at+beat*(i-.5),c[i]+12,beat,.065,'wood')
   }
   melody[bar%16].forEach((n,i)=>{
     if(!n)return
     key(at+beat*i,n,beat*1.8,.26)
     if(i===0||bar>=16)key(at+beat*i,n+12,beat*1.5,.058,'bell')
   })
 }
 render('Garden',.68)
}
// Starlight Camp, a slow 6/8 music box with soft piano arpeggios.
function camp(){
 const eighth=60/132
 const harmony=[[43,55,59,62,69],[42,54,57,62,66],[40,52,55,59,66],[38,50,54,57,62],
 [36,52,55,59,64],[35,50,55,59,62],[33,48,52,55,59],[38,50,55,57,60]]
 const melody=[[79,0,81,83,0,0],[81,0,0,74,0,0],[76,0,79,78,0,0],[74,0,0,0,0,0],
 [72,0,76,79,0,81],[83,0,0,79,0,0],[76,0,0,74,0,72],[74,0,0,0,0,78],
 [79,0,0,86,0,0],[85,0,81,78,0,0],[83,0,0,81,0,79],[78,0,0,74,0,0],
 [76,0,79,84,0,0],[83,0,0,79,0,74],[72,0,0,76,0,79],[78,0,74,0,0,0]]
 start(16*6*eighth)
 melody.forEach((notes,bar)=>{
   const at=bar*6*eighth,c=harmony[bar%8]
   key(at,c[0],2.3,.24,'bass')
   ;[1,2,3,4,3,2].forEach((index,i)=>key(at+i*eighth,c[index],1.6,i===0?.2:.125))
   notes.forEach((n,i)=>{
     if(!n)return
     key(at+i*eighth,n,1.85,.175)
     key(at+i*eighth,n+12,1.4,.054,'bell')
     key(at+(i+1.5)*eighth,n+12,1,.011,'bell')
   })
 })
 render('Camp',.58)
}
// Reef Hop: a 32-bar marimba swing at 112 BPM.
function ocean(){
 const {sin,cos,exp,PI}=Math, bar=240/112, length=bar*32
 start(length)
 const harmony=[
  [38,50,57,61,64],[33,52,57,59,64],[35,50,54,57,61],[31,50,54,57,62],
  [38,50,54,57,64],[40,52,55,59,62],[31,50,54,57,59],[33,52,55,59,62],
  [35,50,54,57,61],[30,49,52,57,61],[31,50,54,57,62],[38,50,57,61,64],
  [40,52,55,59,62],[31,50,54,57,61],[33,52,57,59,62],[33,52,55,57,61]]
 const tune=[
  [69,76,78,81],[76,73,0],[74,78,76,73],[71,69,0],
  [69,76,78,81],[83,79,76],[74,71,69],[71,76,0],
  [78,81,85,83],[81,76,73],[74,78,81,83],[81,76,0],
  [79,76,74,71],[69,74,78],[76,71,74],[73,69,0]]
 // Swing eighths, with a higher answering phrase on the second pass.
 for(let i=0;i<32;i++){
   const [root,...chord]=harmony[i%16],at=i*bar,beat=bar/4
   const notes=tune[i%16],answer=i>=16
   const times=answer?[0,.57,1.57,2.57]:[0,1,1.57,2.57]
   notes.forEach((n,k)=>{
     if(!n)return
     const when=at+beat*times[k],f=tau*hz(n)
     voice(when,.79,k?.18:.22,t=>{
       const p=f*t
       return exp(-5*t)*(sin(p)+.26*sin(2*p)+.23*exp(-12*t)*sin(4.01*p))
     },.006)
     if(answer&&k===0)key(when,n+12,.48,.043,'bell')
   })
   if(i%4!==3)key(at+3.57*beat,tune[(i+1)%16][0],.43,.105,'wood')
   else key(at+3*beat,chord[1]+12,.6,.12,'bell')
   for(let j=0;j<4;j++){
     const tick=at+j*beat
     if(j%2===0){
       key(tick,root+(j===2?7:0),.48,.19,'bass')
       voice(tick,.22,.084,t=>sin(tau*91*t)*exp(-18*t))
     }else{
       voice(tick,.105,.047,t=>exp(-44*t)*(sin(tau*690*t)+.46*sin(tau*1090*t)),.002)
     }
     if(j!==3||i%4!==3){
       chord.slice(1).forEach((n,k)=>key(tick+.57*beat+k*.009,n,.22,.057,'felt'))
     }
   }
   if(answer||i%4===1)key(at+2.57*beat,root+12,.27,.11,'bass')
 }
 render('Ocean',.62)
}
// Galaxy Playground: soft synth arpeggios, a syncopated bass and a star-like lead.
function space(){
 const beat=60/104,bar=beat*4
 start(16*bar)
 const progression=[[41,57,60,64,67],[43,55,59,62,69],[40,55,59,62,64],[45,57,60,64,71],
  [38,53,57,60,64],[43,55,59,62,69],[36,55,60,64,71],[36,55,58,64,69]]
 const melody=[[81,79,76],[74,79,83],[79,76,74],[72,76,81],[77,76,72],[74,71,74],[76,79,84],[82,79,76],
  [81,84,88],[86,83,79],[83,79,76],[81,76,72],[74,77,81],[79,74,71],[72,76,79],[76,72,67]]
 melody.forEach((notes,i)=>{
  const [root,...c]=progression[i%8],at=i*bar
  for(const j of [0,1.5,2.5])key(at+j*beat,root+(j===1.5?12:0),.57,.16,'bass')
  for(let j=0;j<8;j++)key(at+j*beat/2,c[[0,1,2,3,2,1,3,2][j]],.45,.075,'wood')
  notes.forEach((n,k)=>{
   const time=at+[0,1.5,2.5][k]*beat,f=tau*hz(n)
   voice(time,1.75,.144,t=>Math.exp(-2.9*t)*(Math.sin(f*t+.36*Math.sin(f*2*t))+.32*Math.sin(f*t*1.004)),.024)
   key(time+beat*.75,n,.87,.039,'bell')
  })
  c.forEach(n=>voice(at,bar*1.6,.033,t=>Math.sin(Math.PI*t/(bar*1.6))**2*Math.sin(tau*hz(n)*t)))
 })
 render('Space',.56)
}
function quack(){
 start(.66)
 for(const at of [0,.29])voice(at,.23,.6,t=>{
   const p=tau*(at?395:445)*t*(1-.9*t)
   return Math.sin(Math.PI*t/.23)**.6*(Math.sin(p)+.7*Math.sin(2*p)+.5*Math.sin(3*p)+.22*Math.sin(5*p))
 },.018)
 render('Quack',.53)
}
if(process.argv.includes('--space')){space();process.exit(0)}
if(process.argv.includes('--picnic')){quack();process.exit(0)}
if(process.argv.includes('--ocean')){ocean();process.exit(0)}
if(process.argv.includes('--camp')){camp();process.exit(0)}
garden()
if(process.argv.includes('--garden'))process.exit(0)
camp()
ocean()
space()
quack()
const menu=music(false),game=music(true)
function cue(name,len,fn){start(len);fn();render(name,.66)}
function slide(at,f,g,d,a=1){voice(at,d,a,t=>Math.sin(tau*t*(f+(g-f)*t/(2*d)))*Math.exp(-2.4*t/d))}
function chime(arr,step){arr.forEach((n,i)=>key(i*step,n,.63,1,'bell'))}
cue('Tap',.12,()=>slide(0,620,970,.105))
cue('Drop',.19,()=>slide(0,690,285,.17))
cue('Land',.17,()=>slide(0,316,110,.15))
cue('Merge',.58,()=>{slide(0,420,940,.13);key(.074,79,.47,.65,'wood')})
cue('Seed',.94,()=>chime([84,88,91],.09))
cue('Nibble',.32,()=>{for(let i=0;i<3;i++){slide(i*.094,800,420,.08);voice(i*.094,.057,.46,t=>rand()*Math.exp(-36*t))}})
cue('Squeak',.34,()=>{slide(0,844,1180,.095);slide(.08,1090,580,.24)})
cue('Crown',1.17,()=>chime([72,76,79,84,88],.117))
cue('Final',1.6,()=>chime([72,76,79,81,84,88,91,96],.117))
cue('Over',1.87,()=>[76,74,71,72].forEach((n,i)=>key(i*.238,n,.95,.9)))
start(60/84*16+60/108*16)
mix.set(menu.slice(0,Math.round(sr*60/84*16)))
mix.set(game.slice(0,Math.floor(sr*60/108*16)),Math.round(sr*60/84*16))
const cut=Math.round(sr*60/84*16)
mix.forEach((x,i)=>mix[i]*=Math.min(1,Math.abs(i-cut)/1600,(mix.length-i)/12000))
render('../../../CafePreview')
