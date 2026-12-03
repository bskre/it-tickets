import { seed } from './lib';

const KEY = 'it-tickets-v1';

// Сейчас данные лежат в localStorage. Для C#-бэкенда замените тела функций на fetch:
//   GET  /api/tickets        -> список заявок
//   PUT  /api/tickets/{id}   -> сохранение заявки
//   POST /api/tickets        -> создание заявки
export async function getTickets() {
  try {
    const s = localStorage.getItem(KEY);
    if (s) return JSON.parse(s);
  } catch {}
  return seed();
}

export async function saveTickets(tickets) {
  try {
    localStorage.setItem(KEY, JSON.stringify(tickets));
  } catch {}
}
