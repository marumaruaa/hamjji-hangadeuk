// Run node Privacy.cjs to regenerate static pages from the in-game notices.
const fs=require('node:fs'),assert=require('node:assert/strict')
const folder='docs/privacy/'
fs.mkdirSync(folder,{recursive:true})
const languages=[
 ['Ko','ko','index.html','한국어','목차','문의하기','맨 위로','서비스별 개인정보 안내'],
 ['En','en','en.html','English','Contents','Contact','Back to top','Provider privacy notices'],
 ['Ja','ja','ja.html','日本語','目次','お問い合わせ','上に戻る','各社のプライバシー情報']
]
const mail='whwjdgns1130@gmail.com'
const esc=s=>s.replaceAll('&','&amp;').replaceAll('<','&lt;').replaceAll('>','&gt;')
fs.copyFileSync('Assets/Resources/h0.png',folder+'ham.png')
for(const [code,lang,file,label,contents,contact,top,providers] of languages){
 const [header,...sections]=fs.readFileSync('Assets/Resources/Privacy'+code+'.txt','utf8').trim().replaceAll('\r','').split('\n# ')
 const [title,date]=header.split('\n')
 assert.equal(sections.length,10)
 assert.equal(sections[9].split('\n')[2],mail)
 assert(sections[6].includes('Unity')&&sections[6].includes('Google'))
 const blocks=sections.map(s=>s.split('\n').map(esc))
 const nav=languages.map(([,l,url,text])=>`<a lang="${l}" hreflang="${l}" href="${url}"${lang===l?' aria-current="page"':''}>${text}</a>`).join('')
 const list=blocks.map(([h],i)=>`<li><a href="#s${i+1}">${h}</a></li>`).join('\n')
 const body=blocks.map(([h,...paragraphs],i)=>`<section id="s${i+1}">
<h2><span>${String(i+1).padStart(2,'0')}</span>${h}</h2>
${paragraphs.map(p=>p===mail?`<a class="email" href="mailto:${mail}">${mail}</a>`:`<p>${p}</p>`).join('\n')}
${i===6?`<aside>${providers}<br><a href="https://unity.com/legal/privacy-policy">Unity</a> · <a href="https://policies.google.com/privacy?hl=${lang}">Google</a> · <a href="https://developers.google.com/admob/ios/privacy/data-disclosure?hl=${lang}">AdMob SDK</a></aside>`:''}
</section>`).join('\n')
 fs.writeFileSync(folder+file,`<!doctype html>
<html lang="${lang}"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<meta name="robots" content="noindex">
<title>${esc(title)} | 햄찌가 한가득</title>
<link rel="icon" href="ham.png"><link rel="stylesheet" href="style.css"></head>
<body id="top"><header><strong lang="ko">햄찌가 한가득</strong><nav>${nav}</nav></header>
<main><div class="hero"><div><h1>${esc(title)}</h1><p>${esc(date).replace(/ · (\d{4}-\d\d-\d\d)$/,'<br>$1')}</p></div><img alt="" src="ham.png" width="112"></div>
<details open><summary>${contents}</summary><ol>${list}</ol></details>
${body}</main>
<footer><a href="mailto:${mail}">${contact}</a><a href="#top">${top} ↑</a></footer></body></html>\n`)
 console.log(lang,sections.length,'sections')
}
