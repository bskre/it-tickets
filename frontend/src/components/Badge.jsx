import { isOpen, sla } from '../lib';

const COLORS = { 'Новая': 'ac', 'В работе': 'wn', 'Ожидание': '', 'Решена': 'ok', 'Закрыта': '' };

export function Badge({ s }) {
  return <span className={'tag ' + COLORS[s]}>{s}</span>;
}

export function SlaTag({ t, now }) {
  if (t.status === 'Закрыта') return <span className="mu">—</span>;
  const s = sla(t, now);
  if (s.late) return <span className="tag bad">Просрочена</span>;
  if (s.rLate) return <span className="tag bad">Нет реакции</span>;
  return <span className="tag ok">В срок</span>;
}
