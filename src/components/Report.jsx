import { STATUSES, isOpen, sla } from '../lib';

export default function Report({ tickets, now }) {
  const open = tickets.filter(isOpen);
  const late = tickets.filter((t) => t.status !== 'Закрыта' && sla(t, now).late);
  const closed = tickets.filter((t) => t.status === 'Закрыта');
  const by = STATUSES.map((s) => [s, tickets.filter((t) => t.status === s).length]);
  const max = Math.max(1, ...by.map((b) => b[1]));

  return (
    <div>
      <h2>Отчёт</h2>
      <div className="stats">
        <div className="stat"><b>{open.length}</b>открыто</div>
        <div className="stat"><b style={{ color: late.length ? 'var(--bad)' : '' }}>{late.length}</b>просрочено</div>
        <div className="stat"><b>{closed.length}</b>закрыто</div>
      </div>
      <div className="card">
        <h3>По статусам</h3>
        {by.map(([s, n]) => (
          <div className="row" key={s} style={{ margin: '6px 0' }}>
            <span style={{ width: 90 }}>{s}</span>
            <div className="meter" style={{ flex: 1, margin: 0 }}><i style={{ width: (n / max) * 100 + '%' }} /></div>
            <b>{n}</b>
          </div>
        ))}
      </div>
    </div>
  );
}
