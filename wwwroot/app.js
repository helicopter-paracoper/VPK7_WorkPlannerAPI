const $ = id => document.getElementById(id);
const surfaces = {ceiling:'Потолок',walls:'Стены',floor:'Пол'};
const names = {painting:'Покраска',tiling:'Укладка плитки',flooring:'Укладка ламината',wallpapering:'Поклейка обоев',
 waterBased:'Водоэмульсионная краска',acrylic:'Акриловая краска',ceramic:'Керамическая плитка',
 porcelain:'Керамогранит',laminate:'Ламинат',nonwoven:'Флизелиновые обои',vinyl:'Виниловые обои'};
let version = 0;
const time = m => Math.floor(m/60)+' ч '+String(m%60).padStart(2,'0')+' мин';
const num = v => v.toLocaleString('ru-RU',{maximumFractionDigits:4});
function add(parent,tag,value,cls=''){
 const e=document.createElement(tag);
 e.className=cls; e.textContent=value; parent.append(e); return e;
}
function reset(){
 version++;
 for(const key of ['days','timeline','money','alert','raw']) $(key).textContent='';
 $('supplies').textContent='Заполните форму для расчёта.';
 $('time').textContent='—';
 $('go').disabled=false;
}
function display(result){
 const plan=result.plan;
 $('time').textContent=time(plan.totalMinutes);
 $('days').textContent='Дней по 8 часов с округлением вверх — '+plan.workingDays;
 for(const i of plan.items){
  const line=add($('timeline'),'div','','row');
  add(line,'span',surfaces[i.surface]+' · '+num(i.area)+' м² × '+i.minutesPerM2+' мин/м²');
  add(line,'b',time(i.minutes));
  const bar=add($('timeline'),'div','','bar');
  add(bar,'div','').style.width=100*i.minutes/plan.baseMinutes+'%';
 }
 if(plan.bufferMinutes)add($('timeline'),'div','Резерв времени + '+time(plan.bufferMinutes),'row');
 $('supplies').textContent='';
 for(const p of result.purchases){
  const item=add($('supplies'),'div','');
  const line=add(item,'div','','row');
  const s=p.supply;
  add(line,'span',names[p.material]);
  add(line,'b',num(s.quantity)+' '+s.unit);
  add(item,'small','На '+num(p.area)+' м²'+(s.packageCount===null?' · без округления до упаковок':' · упак. '+s.packageCount));
  if(p.note)add(item,'small',p.note);
  if(p.estimateRub!=null)add(item,'small','С работой — '+num(p.estimateRub)+' ₽');
 }
 if(result.estimateStatus==='complete')$('money').textContent='Материалы и работы — '+num(result.totalRub)+' ₽ без доставки';
 if(result.estimateStatus==='incomplete')$('money').textContent='Не для всех позиций получена цена. Итог сметы не рассчитан.';
 if(result.estimateStatus==='disabled')$('money').textContent='Estimate Calculator не подключён. План и закупка рассчитаны.';
}
function fill(select,keys){
 select.replaceChildren();
 for(const key of new Set(keys))select.add(new Option(names[key]||key,key));
}
function buildFields(s,norms){
 const row=add($('rows'),'section','');row.id=s;
 row.innerHTML='<label><input type="checkbox" checked>'+surfaces[s]+'</label><div class="fields"><label>Площадь, м²<input type="number" min="0.01" max="10000" step="0.01" required></label><label>Работа<select></select></label><label>Материал<select></select></label></div>';
 const [on,area,work,mat]=row.querySelectorAll('input,select');
 area.value=s==='walls'?36:12;
 const list=norms.filter(n=>n.surface===s);
 fill(work,list.map(n=>n.workType));
 work.value={ceiling:'painting',walls:'wallpapering',floor:'tiling'}[s];
 work.onchange=()=>fill(mat,list.filter(n=>n.workType===work.value).map(n=>n.material));
 work.onchange();
 on.onchange=()=>{ for(const field of [area,work,mat])field.disabled=!on.checked; };
}
async function request(path,body){
 const url=$('server').value+'/api/v1/room/'+path;
 const response=await fetch(url,{method:body?'POST':'GET',signal:AbortSignal.timeout(45000),
  headers:body?{'Content-Type':'application/json'}:{},body:body?JSON.stringify(body):undefined});
 const obj=await response.json();
 if(!response.ok)throw Error(obj.message||'Ошибка '+response.status+'. Проверьте поля и адреса API.');
 return obj;
}
function error(e){
 $('alert').textContent=e.name==='Error'?e.message:'Сервис не отвечает. Проверьте подключение, адреса API и CORS.';
}
async function calculate(event){
 event.preventDefault();
 reset();
 const v=version;
 const body={bufferPercent:+$('buffer').value,reservePercent:+$('reserve').value,roundToPack:$('pack').checked,includeEstimate:$('estimate').checked};
 for(const s in surfaces){
  const [on,a,w,m]=$(s).querySelectorAll('input,select');
  if(on.checked)body[s]={area:+a.value,workType:w.value,material:m.value};
 }
 if(!Object.keys(surfaces).some(s=>body[s])){ $('alert').textContent='Выберите хотя бы одну поверхность.';return; }
 $('go').disabled=true;
 $('raw').textContent='POST /api/v1/room/calculate\n'+JSON.stringify(body,null,2);
 try{
  const result=await request('calculate',body);
  if(v!==version)return;
  $('raw').textContent+='\n\nРезультат\n'+JSON.stringify(result,null,2);
  display(result);
 }catch(e){if(v===version)error(e)}
 finally{if(v===version)$('go').disabled=false}
}
async function load(){
 reset();const v=version;
 $('go').disabled=true;$('rows').replaceChildren();$('state').textContent='Загрузка справочников…';
 $('room').oninput=null;
 try{
  const data=await request('norms');
  if(v!==version)return;
  for(const s in surfaces)buildFields(s,data.work);
  $('state').textContent=data.estimateConfigured?'Адрес сервиса смет задан.':'Сервис смет не настроен. Время и материалы доступны.';
  $('room').oninput=reset;
  $('go').disabled=false;
  $('room').requestSubmit();
 }catch(e){if(v===version){error(e);$('state').textContent='После восстановления связи обновите страницу.'}}
}
for(const [name,url] of Object.entries(services))$('server').add(new Option(name,url.replace(/\/$/,'')));
$('server').onchange=load;
$('room').onsubmit=calculate;
load();
