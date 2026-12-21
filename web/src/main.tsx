// About this file:
// Entry point: puts <App /> into the page's #root element.
// StrictMode runs extra checks while you develop; it changes nothing for users.

import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { App } from './App';
import './styles.css';

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <App />
  </StrictMode>,
);
