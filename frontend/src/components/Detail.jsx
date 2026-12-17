import { useState } from 'react';
import { USERS, uname, fmt, dur, isOpen, sla } from '../lib';
import { Badge } from './Badge.jsx';
import { useTicketEdit } from '../contexts/TicketEditContext.jsx';
import { createComment } from '../api.js';

function Meter({ label, used, lim, late }) {
  const p = Math.min(100, (used / lim) * 100);
  return (
    <div>
      <div className="row" style={{ justifyContent: 'space-between' }}>
        <span>{label}</span>
        <span className={late ? '' : 'mu'} style={late ? { color: 'var(--bad)' } : {}}>
          {late ? 'просрочено на ' + dur(used - lim) : 'осталось ' + dur(lim - used)}
        </span>
      </div>
      <div className={'meter ' + (late ? 'bad' : '')}><i style={{ width: p + '%' }} /></div>
    </div>
  );
}

const NEXT = { 'Новая': ['В работе'], 'В работе': ['Ожидание', 'Решена'], 'Ожидание': ['В работе'], 'Решена': [], 'Закрыта': [] };

export default function Detail({ me, t, now, upd, back }) {
  const [txt, setTxt] = useState('')
  const [editError, setEditError] = useState('')
  const { editTicket } = useTicketEdit()
  const s = sla(t, now)
  const exec = me.role === 'Исполнитель'
  const mgr = me.role === 'Руководитель' || me.role === 'Администратор'
  const own = t.author === me.id
  const log = (x, text) => [...x.log, { at: now, who: me.id, text }]

  const runEdit = async (changes) => {
    setEditError('')
    try {
      await editTicket(t.id, changes);
    } catch (error) {
      setEditError(error.message)
    }
  };
  const move = (st) => runEdit({ status: st, assignee: t.assignee })

  const take = () => runEdit({ assignee: me.id, status: 'В работе' })

  const assign = (e) => runEdit({ assignee: e.target.value || null, status: t.status })

  const send = async () => {
    const text = txt.trim();
    if (!text) return;

    setEditError('');
    try {
      const comment = await createComment(t.id, text, me.id);
      upd(t.id, (x) => ({
        ...x,
        firstAt: x.firstAt || (x.assignee === me.id ? comment.at : null),
        comments: [...x.comments, comment],
      }));
      setTxt('');
    } catch (error) {
      setEditError(error.message);
    }
  };

  return (
    <div>
      <button className="btn" onClick={back}>← К списку</button>
      <h2 style={{ marginTop: 14 }}>#{t.id} {t.subject}</h2>
      <div className="grid">
        <div>
          <div className="card">
            <div className="row" style={{ marginBottom: 10 }}>
              <Badge s={t.status} />
              <span className="tag">{t.type}</span>
              <span className="tag">{t.priority}</span>
              <span className="tag">{t.category}</span>
            </div>
            <p style={{ margin: 0 }}>{t.desc}</p>
          </div>
          <div className="card">
            <h3>Комментарии</h3>
            {t.comments.length ? (
              t.comments.map((c, i) => (
                <div className="cm" key={i}>
                  <b>{uname(c.who)}</b> <span className="mu">{fmt(c.at)}</span>
                  <div>{c.text}</div>
                </div>
              ))
            ) : (
              <p className="mu">Пока никто не писал.</p>
            )}
            {t.status !== 'Закрыта' && (
              <>
                <textarea value={txt} onChange={(e) => setTxt(e.target.value)} placeholder="Написать комментарий" aria-label="Комментарий" />
                <div style={{ marginTop: 8 }}><button className="btn pri" onClick={send}>Отправить</button></div>
              </>
            )}
          </div>
          <div className="card">
            <h3>История</h3>
            {t.log.map((l, i) => <div className="mu" key={i}>{fmt(l.at)} — {uname(l.who)}: {l.text}</div>)}
          </div>
        </div>
        <div>
          <div className="card">
            <h3>SLA <span className="mu">({s.mode === '24x7' ? '24×7' : '8×5'})</span></h3>
            <Meter label="Реакция" used={s.ru} lim={s.rl} late={s.rBreach} />
            <Meter label="Решение" used={s.used} lim={s.lim} late={s.late} />
            {t.status === 'Ожидание' && <p className="mu">Таймер решения приостановлен.</p>}
            {s.late && isOpen(t) && (
              <p style={{ color: 'var(--bad)', margin: 0 }}>Эскалация: срок нарушен, руководитель отдела уведомлён.</p>
            )}
          </div>
          <div className="card">
            <h3>Действия</h3>
            <p className="mu" style={{ margin: '0 0 8px' }}>
              Заявитель: {uname(t.author)}<br />Исполнитель: {uname(t.assignee)}
            </p>
            <div className="row">
              {exec && !t.assignee && t.status === 'Новая' && <button className="btn pri" onClick={take}>Взять в работу</button>}
              {(exec || mgr) && t.assignee && NEXT[t.status].map((st) => (
                <button className="btn" key={st} onClick={() => move(st)}>
                  {st === 'В работе' && t.status === 'Ожидание' ? 'Вернуть в работу' : st === 'Решена' ? 'Отметить решённой' : '→ ' + st}
                </button>
              ))}
              {own && t.status === 'Решена' && (
                <>
                  <button className="btn pri" onClick={() => move('Закрыта', 'Заявитель подтвердил решение')}>Подтвердить и закрыть</button>
                  <button className="btn" onClick={() => move('В работе', 'Заявитель вернул в работу')}>Не решено</button>
                </>
              )}
            </div>
            {editError && <p style={{ color: 'var(--bad)' }} role="alert">{editError}</p>}
            {mgr && (
              <>
                <label>Назначить исполнителя</label>
                <select value={t.assignee || ''} onChange={assign}>
                  <option value="">— не назначен —</option>
                  {USERS.filter((u) => u.role === 'Исполнитель').map((u) => <option key={u.id} value={u.id}>{u.name}</option>)}
                </select>
              </>
            )}
          </div>
        </div>
      </div>
    </div>
  );
}
