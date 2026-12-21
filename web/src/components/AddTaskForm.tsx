// About this file:
// The form for adding a task. It checks that both fields are filled before calling onAdd,
// and shows a message if something is missing or the API refuses the task.

import { useState, type FormEvent } from 'react';

export interface AddTaskFormProps {
  onAdd: (title: string, dueDate: string) => Promise<void>;
}

export function AddTaskForm({ onAdd }: AddTaskFormProps) {
  const [title, setTitle] = useState('');
  const [dueDate, setDueDate] = useState('');
  const [message, setMessage] = useState<string | null>(null);

  async function handleSubmit(event: FormEvent) {
    event.preventDefault();
    if (!title.trim() || !dueDate) {
      setMessage('Enter a task and a due date.');
      return;
    }
    try {
      await onAdd(title.trim(), dueDate);
      setTitle('');
      setDueDate('');
      setMessage(null);
    } catch (e) {
      setMessage(e instanceof Error ? e.message : 'Could not add the task.');
    }
  }

  return (
    <form className="add" onSubmit={handleSubmit}>
      <label>
        Task <input value={title} onChange={(e) => setTitle(e.target.value)} />
      </label>
      <label>
        Due <input type="date" value={dueDate} onChange={(e) => setDueDate(e.target.value)} />
      </label>
      <button type="submit">Add task</button>
      {message && <p className="message">{message}</p>}
    </form>
  );
}
