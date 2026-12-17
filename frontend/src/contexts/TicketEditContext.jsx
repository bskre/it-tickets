import { createContext, useContext } from 'react';

const TicketEditContext = createContext(null);

export function TicketEditProvider({ value, children }) {
  return <TicketEditContext.Provider value={value}>{children}</TicketEditContext.Provider>;
}

export function useTicketEdit() {
  const context = useContext(TicketEditContext);
  if (!context) throw new Error('useTicketEdit должен использоваться внутри TicketEditProvider');
  return context;
}
