// Run with Node 20+ and sharp. Geometry is expressed in a 128-unit grid.
const fs=require('node:fs'), sharp=require('sharp');
const svg=`<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 128 128" width="1024" height="1024">
<title>NightShift</title>
<rect width="128" height="128" rx="29" fill="#131B30"/>
<path fill="#A5B4FC" d="M70 18A46 46 0 1 0 104 88C59 100 34 47 70 18Z"/>
<path fill="#FACC69" d="M88 21 59 62H78L73 80 107 46H86L95 21Z"/>
</svg>\n`;
async function build(){
 const save=(name,data)=>fs.writeFileSync('brand/'+name,data);
 save('nightshift-logo.svg',svg); save('favicon.svg',svg);
 const sizes=[16,24,32,48,64,128,256], header=Buffer.alloc(6+16*sizes.length);
 header.writeUInt16LE(1,2); header.writeUInt16LE(sizes.length,4);
 const blocks=[header];let offset=header.length;
 for (let i=0;i<sizes.length;i++){
   const n=sizes[i], png=await sharp(Buffer.from(svg)).resize(n).png().toBuffer();
   save('nightshift-'+n+'.png',png);
   const pos=6+i*16; header[pos]=header[pos+1]=n%256;
   header.writeUInt16LE(1,pos+4);header.writeUInt16LE(32,pos+6);
   header.writeUInt32LE(png.length,pos+8);header.writeUInt32LE(offset,pos+12);
   blocks.push(png);offset+=png.length;
 }
 save('nightshift-logo.png',await sharp(Buffer.from(svg)).png().toBuffer());
 save('nightshift-icon.ico',Buffer.concat(blocks));save('favicon.ico',Buffer.concat(blocks));
 for(const n of ['favicon.svg','favicon.ico','nightshift-logo.svg']) fs.copyFileSync('brand/'+n,'site/assets/'+n);
}
build().catch(e=>{console.error(e);process.exitCode=1});
