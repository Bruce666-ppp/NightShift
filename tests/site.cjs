const {chromium}=require('playwright');
const assert=require('node:assert/strict');
const fs=require('node:fs'),path=require('node:path');
const {pathToFileURL}=require('node:url');
const root=process.argv[2]||pathToFileURL(path.resolve('site/index.html')).href;
(async()=>{
 fs.mkdirSync('.build',{recursive:true});
 const browser=await chromium.launch({channel:'msedge',headless:true});
 try{
 for(const width of [320,390,768,1440]){
  const page=await browser.newPage({viewport:{width,height:900},reducedMotion:'reduce'});
  const errors=[];
  page.on('pageerror',err=>errors.push(err.message));
  page.on('response',res=>{if(res.status()>=400)errors.push(res.url())});
  for(const lang of ['en','zh']){
   await page.goto(root+'?lang='+lang,{waitUntil:'load',timeout:45000});
   assert.equal(await page.locator('html').getAttribute('lang'),lang==='en'?'en':'zh-CN');
   assert(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth));
   assert(await page.evaluate(()=>Array.from(document.images).every(x=>x.naturalWidth>0)));
   assert.equal(await page.locator('article').count(),6);
   assert.equal(await page.locator('li').count(),6);
   assert.equal(await page.locator('details').count(),8);
   if(width===390||width===1440)await page.screenshot({path:'.build/web-'+width+lang+'.png'});
   await page.locator('.small').click();
   assert(page.url().endsWith('#download'));
   assert(await page.evaluate(()=>[...document.querySelectorAll('[data-file]')].length===5&&[...document.querySelectorAll('[data-file]')].every(a=>a.href==='https://github.com/Bruce666-ppp/NightShift/releases/download/v0.3.0/'+a.dataset.file)));
   for(const el of await page.locator('summary').all())await el.click();
   assert.equal(await page.locator('details[open]').count(),8);
   assert(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth));
   assert(await page.evaluate(()=>[...document.querySelectorAll('a[href^="#"]')].every(e=>document.querySelector(e.hash))));
   await page.locator('#language').click();
   await page.waitForFunction(l=>document.documentElement.lang!==l,lang==='en'?'en':'zh-CN');
   assert.deepEqual(errors,[]);
   console.log('PASS',lang,width);
  }
  await page.close();
 }
 }finally{await browser.close()}
})().catch(err=>{console.error(err);process.exitCode=1});
