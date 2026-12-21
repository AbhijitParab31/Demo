// About this file:
// Sample tasks for the tests, with fixed dates so results never change.

import type { Task } from '../types';

/** Sample tasks for the tests, with fixed dates. */
export const tasks: Task[] = [
  { id: 1, title: 'Prepare sprint demo', dueDate: '2026-03-08', done: false, isOverdue: true },
  { id: 3, title: 'Update onboarding guide', dueDate: '2026-03-10', done: false, isOverdue: false },
  { id: 5, title: 'Fix login timeout', dueDate: '2026-03-05', done: true, isOverdue: false },
];
