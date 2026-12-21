// About this file:
// Tests for AddTaskForm: it sends the task and date, and asks for missing fields.

import { fireEvent, render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it, vi } from 'vitest';
import { AddTaskForm } from '../components/AddTaskForm';

describe('AddTaskForm', () => {
  it('sends the task and due date', async () => {
    const onAdd = vi.fn(async () => {});
    render(<AddTaskForm onAdd={onAdd} />);
    await userEvent.type(screen.getByLabelText('Task'), 'Write release notes');
    fireEvent.change(screen.getByLabelText('Due'), { target: { value: '2026-12-31' } });
    await userEvent.click(screen.getByRole('button', { name: 'Add task' }));
    expect(onAdd).toHaveBeenCalledWith('Write release notes', '2026-12-31');
  });

  it('asks for a task and date when one is missing', async () => {
    const onAdd = vi.fn(async () => {});
    render(<AddTaskForm onAdd={onAdd} />);
    await userEvent.click(screen.getByRole('button', { name: 'Add task' }));
    expect(screen.getByText('Enter a task and a due date.')).toBeInTheDocument();
    expect(onAdd).not.toHaveBeenCalled();
  });
});
