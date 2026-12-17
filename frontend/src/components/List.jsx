import { useState } from 'react';
import { STATUSES, USERS, uname, fmt } from '../lib';
import { exportExcel } from '../exportExcel';
import { Badge, SlaTag } from './Badge.jsx';

export default function List({ me, tickets, now, open, mine }) {
  const [f, setF] = useState({ q: '', st: '', type: '', as: '' })
  const upd = (k) => (e) => setF({ ...f, [k]: e.target.value })
  const rows = tickets
    .filter(
      (t) =>
        (!f.st || t.status === f.st) &&
        (!f.type || t.type === f.type) &&
        (!f.as || t.assignee === f.as) &&
        (!f.q || (t.subject + t.id).toLowerCase().includes(f.q.toLowerCase()))
    )
    .sort((a, b) => b.created - a.created)
    
  return (
    <div>
      <h2>{mine ? 'Мои заявки' : 'Заявки'}</h2>
      <div className="bar">
        <input placeholder="Поиск по теме или номеру" value={f.q} onChange={upd('q')} aria-label="Поиск" />
        <select value={f.st} onChange={upd('st')} aria-label="Статус">
          <option value="">Все статусы</option>
          {STATUSES.map((s) => <option key={s}>{s}</option>)}
        </select>
        <select value={f.type} onChange={upd('type')} aria-label="Тип">
          <option value="">Все типы</option>
          <option>Инцидент</option>
          <option>Запрос на обслуживание</option>
        </select>
        {me.role !== 'Заявитель' && (
          <select value={f.as} onChange={upd('as')} aria-label="Исполнитель">
            <option value="">Все исполнители</option>
            {USERS.filter((u) => u.role === 'Исполнитель').map((u) => (
              <option key={u.id} value={u.id}>{u.name}</option>
            ))}
          </select>
        )}
        <button className="btn" onClick={() => exportExcel(rows)}>Экспорт в Excel</button>
      </div>
      <div className="box">
        <table>
          <thead>
            <tr><th>№</th><th>Тема</th><th>Тип</th><th>Статус</th><th>Приоритет</th><th>Исполнитель</th><th>SLA</th></tr>
          </thead>
          <tbody>
            {rows.map((t) => (
              <tr key={t.id} tabIndex={0} onClick={() => open(t.id)} onKeyDown={(e) => e.key === 'Enter' && open(t.id)}>
                <td className="mu">{t.id}</td>
                <td>
                  {t.subject}
                  <div className="mu" style={{ fontSize: 12.5 }}>{t.category} · {fmt(t.created)}</div>
                </td>
                <td>{t.type === 'Инцидент' ? 'Инцидент' : 'Запрос'}</td>
                <td><Badge s={t.status} /></td>
                <td>{t.priority}</td>
                <td>{uname(t.assignee)}</td>
                <td><SlaTag t={t} now={now} /></td>
              </tr>
            ))}
          </tbody>
        </table>
        {!rows.length && (
          <p className="mu" style={{ padding: 16 }}>
            Заявок по этим условиям нет. Сбросьте фильтры или создайте новую заявку.
          </p>
        )}
      </div>
    </div>
  );
}
