// About this file:
// send() calls fetch and turns any non-success answer into an error with the status code.
// Each exported function is one API call.

// Every call to the .NET API lives here. Components never call fetch themselves.
import type { Task, TaskSummary } from './types';

async function send<T>(url: string, init?: RequestInit): Promise<T> {
  const response = await fetch(url, init);
  if (!response.ok) {
    throw new Error(`the API answered ${response.status} for ${url}`);
  }
  return (await response.json()) as T;
}

export const getTasks = () => send<Task[]>('/api/tasks');

export const getSummary = () => send<TaskSummary>('/api/tasks/summary');

export const addTask = (title: string, dueDate: string) =>
  send<Task>('/api/tasks', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ title, dueDate }),
  });

export const completeTask = (id: number) => send<Task>(`/api/tasks/${id}/complete`, { method: 'POST' });
