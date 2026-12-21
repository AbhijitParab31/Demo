// About this file:
// The page itself. It keeps the state (tasks, summary, error), loads both from the API with
// load(), and passes the data to SummaryBar, AddTaskForm and TaskList.
// After a task is added (or marked done, from step 4) it loads the data again.
// If the API can't be reached, it shows an error with a 'Try again' button.

import { useCallback, useEffect, useState } from 'react';
import { addTask, completeTask, getSummary, getTasks } from './api';
import { AddTaskForm } from './components/AddTaskForm';
import { SummaryBar } from './components/SummaryBar';
import { TaskList } from './components/TaskList';
import type { Task, TaskSummary } from './types';

const today = new Date().toLocaleDateString('en-CA'); // YYYY-MM-DD, local time

export function App() {
  const [tasks, setTasks] = useState<Task[]>([]);
  const [summary, setSummary] = useState<TaskSummary | null>(null);
  const [error, setError] = useState<string | null>(null);

  const load = useCallback(async () => {
    try {
      const [list, numbers] = await Promise.all([getTasks(), getSummary()]);
      setTasks(list);
      setSummary(numbers);
      setError(null);
    } catch (e) {
      setError(e instanceof Error ? e.message : 'unknown error');
    }
  }, []);

  useEffect(() => {
    void load();
  }, [load]);

  async function handleAdd(title: string, dueDate: string) {
    await addTask(title, dueDate);
    await load();
  }

  async function handleComplete(id: number) {
    await completeTask(id);
    await load();
  }

  return (
    <main>
      <h1>Task tracker</h1>
      <p className="today">Today is {today}</p>
      {error && (
        <div role="alert" className="error">
          <p>Can't load the tasks. Is the API running? ({error})</p>
          <button onClick={() => void load()}>Try again</button>
        </div>
      )}
      {!error && !summary && <p>Loading tasks…</p>}
      {!error && summary && (
        <>
          <SummaryBar summary={summary} />
          <AddTaskForm onAdd={handleAdd} />
          <TaskList tasks={tasks} onComplete={(id) => void handleComplete(id)} />
        </>
      )}
    </main>
  );
}
