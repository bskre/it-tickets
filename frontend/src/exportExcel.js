import * as XLSX from 'xlsx';
import { uname } from './lib';

export function exportExcel(rows) {
  const data = rows.map((ticket) => ({
    'Ticket #': ticket.id,
    Subject: ticket.subject,
    Type: ticket.type,
    Status: ticket.status,
    Priority: ticket.priority,
    Category: ticket.category,
    Requester: uname(ticket.author),
    Assignee: uname(ticket.assignee),
    Description: ticket.desc,
    Created: ticket.created ? new Date(ticket.created) : '',
    'First response': ticket.firstAt ? new Date(ticket.firstAt) : '',
    Resolved: ticket.resolvedAt ? new Date(ticket.resolvedAt) : '',
  }));

  const worksheet = XLSX.utils.json_to_sheet(data);
  worksheet['!cols'] = [
    { wch: 10 }, { wch: 36 }, { wch: 28 }, { wch: 20 }, { wch: 18 },
    { wch: 24 }, { wch: 24 }, { wch: 24 }, { wch: 60 },
    { wch: 20 }, { wch: 20 }, { wch: 20 },
  ];
  const workbook = XLSX.utils.book_new();
  XLSX.utils.book_append_sheet(workbook, worksheet, 'Tickets');
  XLSX.writeFile(workbook, `tickets-${new Date().toISOString().slice(0, 10)}.xlsx`);
}
