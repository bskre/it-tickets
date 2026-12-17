export const H=36e5,D=24*H;
export const STATUSES=['Новая','В работе','Ожидание','Решена','Закрыта'];
export const PRIO={'Критический':{r:1,s:4,m:'24x7'},'Высокий':{r:2,s:8,m:'24x7'},'Средний':{r:4,s:16,m:'8x5'},'Низкий':{r:8,s:40,m:'8x5'}};
export const CATS={'Сеть и VPN':'u2','Оборудование':'u2','Программы':'u3','Доступы и учётки':'u3'};
export const USERS=[
 {id:'u1',name:'Анна Орлова',role:'Заявитель'},{id:'u2',name:'Игорь Власов',role:'Исполнитель'},
 {id:'u3',name:'Мария Седова',role:'Исполнитель'},{id:'u4',name:'Павел Громов',role:'Руководитель'},
 {id:'u5',name:'Админ',role:'Администратор'}];
export const uname=id=>(USERS.find(u=>u.id===id)||{}).name||'не назначен';
export const fmt=t=>new Date(t).toLocaleString('ru-RU',{day:'2-digit',month:'2-digit',hour:'2-digit',minute:'2-digit'});
export const dur=ms=>{const m=Math.round(Math.abs(ms)/6e4);return m>=60?Math.floor(m/60)+' ч '+(m%60)+' мин':m+' мин'};

// Время SLA: 24x7 — календарное, 8x5 — рабочие часы пн–пт 9:00–18:00
export function elapsed(a,b,mode){
 if(mode==='24x7')return Math.max(0,b-a);
 let s=0;
 const d=new Date(a);
 d.setHours(0,0,0,0);
 while(d<b){
  const w=d.getDay();
  if(w>0&&w<6){
    const o=new Date(d)
    .setHours(9,0,0,0),
    c=new Date(d).setHours(18,0,0,0);
    s+=Math.max(0,Math.min(b,c)-Math.max(a,o))}d.
    setDate(d.getDate()+1)}
 return s}
export function sla(t,now){
 const p=PRIO[t.priority],end=t.resolvedAt||now;
 const paused=t.pausedTotal+(t.status==='Ожидание'?now-t.pausedAt:0);
 const used=Math.max(0,elapsed(t.created,end,p.m)-paused),lim=p.s*H;
 const ru=elapsed(t.created,t.firstAt||now,p.m),rl=p.r*H;
 return{used,lim,ru,rl,late:used>lim,rLate:!t.firstAt&&ru>rl,rBreach:ru>rl,mode:p.m}}
export const isOpen=t=>t.status!=='Закрыта'&&t.status!=='Решена';

export function seed(){
 const n=Date.now(),mk=(id,type,subject,desc,priority,category,author,assignee,status,ago,extra={})=>({id,type,subject,desc,priority,category,author,assignee,status,created:n-ago,firstAt:null,resolvedAt:null,pausedAt:0,pausedTotal:0,comments:[],log:[{at:n-ago,who:author,text:'Заявка создана'}],...extra});
 return[
  mk(1,'Инцидент','Не работает VPN из дома','После обновления клиент пишет «ошибка 809».','Высокий','Сеть и VPN','u1','u2','В работе',3*H,{firstAt:n-2.5*H,comments:[{at:n-2.5*H,who:'u2',text:'Проверяю настройки шлюза, вернусь с ответом.'}]}),
  mk(2,'Запрос на обслуживание','Нужен второй монитор','Прошу выдать монитор 24" на рабочее место.','Низкий','Оборудование','u1','u2','Новая',D),
  mk(3,'Инцидент','Не печатает принтер на 3 этаже','Все задания висят в очереди.','Средний','Оборудование','u1',null,'Новая',2*H),
  mk(4,'Запрос на обслуживание','Установить Visio','Нужна лицензия для схем сети.','Средний','Программы','u1','u3','Ожидание',2*D,{firstAt:n-2*D+H,pausedAt:n-D,comments:[{at:n-D,who:'u3',text:'Ждём подтверждения закупки лицензии.'}]}),
  mk(5,'Инцидент','Не открывается 1С','Пишет «лицензия не найдена».','Критический','Программы','u1','u3','Закрыта',3*D,{firstAt:n-3*D+0.3*H,resolvedAt:n-3*D+2*H})]}
