import { useState } from 'react';
import { PRIO, CATS, uname } from '../lib';

export default function NewForm({ add }) {
  const [v, setV] = useState({ type: 'Инцидент', subject: '', desc: '', priority: 'Средний', category: Object.keys(CATS)[0] });
  const [err, setErr] = useState('');
  const set = (k) => (e) => setV({ ...v, [k]: e.target.value });

  const submit = async () => {
    if (v.subject.trim().length < 5) return setErr('Укажите тему — не короче 5 символов.');
    if (!v.desc.trim()) return setErr('Опишите, что случилось или что нужно сделать.');
    try {
      await add(v);
      setErr('');
    } catch (error) {
      setErr(error.message);
    }
  };

  return (
    <div className="form">
      <h2>Новая заявка</h2>
      <label>Тип</label>
      <select value={v.type} onChange={set('type')}>
        <option value="Инцидент">Инцидент — что-то сломалось</option>
        <option value="Запрос на обслуживание">Запрос на обслуживание — нужно что-то сделать</option>
      </select>
      <label>Тема</label>
      <input value={v.subject} onChange={set('subject')} />
      <label>Описание</label>
      <textarea value={v.desc} onChange={set('desc')} />
      <label>Приоритет</label>
      <select value={v.priority} onChange={set('priority')}>
        {Object.entries(PRIO).map(([k, p]) => (
          <option key={k} value={k}>{k} — решение за {p.s} ч ({p.m === '24x7' ? '24×7' : '8×5'})</option>
        ))}
      </select>
      <label>Категория</label>
      <select value={v.category} onChange={set('category')}>
        {Object.keys(CATS).map((c) => <option key={c}>{c}</option>)}
      </select>
      <p className="mu">Исполнитель назначится автоматически по категории: {uname(CATS[v.category])}.</p>
      {err && <p style={{ color: 'var(--bad)' }} role="alert">{err}</p>}
      <button className="btn pri" onClick={submit}>Создать заявку</button>
    </div>
  );
}
