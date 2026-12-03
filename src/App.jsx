import { useEffect, useMemo, useState } from 'react';
import { USERS, CATS, uname } from './lib';
import { getTickets, saveTickets } from './api';
import List from './components/List.jsx';
import NewForm from './components/NewForm.jsx';
import Detail from './components/Detail.jsx';
import Report from './components/Report.jsx';

export default function App() {
  const [tickets, setTickets] = useState(null);
  const [meId, setMe] = useState('u1');
  const [view, setView] = useState('list');
  const [sel, setSel] = useState(null);
  const [now, setNow] = useState(Date.now());
  const me = USERS.find((u) => u.id === meId);

  useEffect(() => { getTickets().then(setTickets); }, []);
  useEffect(() => { if (tickets) saveTickets(tickets); }, [tickets]);
  useEffect(() => {
    const i = setInterval(() => setNow(Date.now()), 30000);
    return () => clearInterval(i);
  }, []);

  const visible = useMemo(
    () =>
      (tickets || []).filter((t) =>
        me.role === 'Заявитель' ? t.author === me.id
        : me.role === 'Исполнитель' ? t.assignee === me.id || (!t.assignee && CATS[t.category] === me.id)
        : true
      ),
    [tickets, me]
  );

  if (!tickets) return <main>Загрузка…</main>;

  const upd = (id, fn) => setTickets((ts) => ts.map((t) => (t.id === id ? fn(t) : t)));
  const add = (v) => {
    const id = Math.max(0, ...tickets.map((t) => t.id)) + 1;
    const n = Date.now();
    const a = CATS[v.category];
    setTickets([
      { ...v, id, author: me.id, assignee: a, status: 'Новая', created: n, firstAt: null, resolvedAt: null, pausedAt: 0, pausedTotal: 0, comments: [],
        log: [{ at: n, who: me.id, text: 'Заявка создана' }, { at: n, who: 'u5', text: 'Автоназначение: ' + uname(a) }] },
      ...tickets,
    ]);
    setSel(id);
    setView('detail');
  };
  const go = (v) => () => { setView(v); setSel(null); };
  const tk = tickets.find((t) => t.id === sel);
  const showReport = me.role === 'Руководитель' || me.role === 'Администратор';

  return (
    <div className="app">
      <aside>
        <h1>IT-заявки</h1>
        <button className={'nav ' + (view === 'list' ? 'on' : '')} onClick={go('list')}>
          {me.role === 'Заявитель' ? 'Мои заявки' : 'Заявки'}
        </button>
        <button className={'nav ' + (view === 'new' ? 'on' : '')} onClick={go('new')}>Создать заявку</button>
        {showReport && <button className={'nav ' + (view === 'report' ? 'on' : '')} onClick={go('report')}>Отчёт</button>}
        <div className="who">
          <label htmlFor="u" style={{ margin: '0 0 4px' }}>Войти как (демо)</label>
          <select id="u" value={meId} onChange={(e) => { setMe(e.target.value); setView('list'); setSel(null); }} style={{ width: '100%' }}>
            {USERS.map((u) => <option key={u.id} value={u.id}>{u.name} — {u.role}</option>)}
          </select>
        </div>
      </aside>
      <main>
        {view === 'new' ? <NewForm add={add} />
        : view === 'report' ? <Report tickets={tickets} now={now} />
        : view === 'detail' && tk ? <Detail key={tk.id} me={me} t={tk} now={now} upd={upd} back={go('list')} />
        : <List me={me} tickets={visible} now={now} mine={me.role === 'Заявитель'} open={(id) => { setSel(id); setView('detail'); }} />}
      </main>
    </div>
  );
}
