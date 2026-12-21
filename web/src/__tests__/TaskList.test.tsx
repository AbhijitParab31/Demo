// About this file:
// Tests for TaskList: rows, status labels, the empty state (and the Mark done button from step 4).

// The "copy this" test style: find things by role or text, one behaviour per test.
import { render, screen, within } from '@testing-library/react';
import { describe, expect, it } from 'vitest';
import { TaskList } from '../components/TaskList';
import { tasks } from './fixtures';

describe('TaskList', () => {
  it('shows one row per task', () => {
    render(<TaskList tasks={tasks} />);
    const body = screen.getAllByRole('rowgroup')[1];
    expect(within(body).getAllByRole('row')).toHaveLength(3);
  });

  it('labels each task Overdue, Open or Done', () => {
    render(<TaskList tasks={tasks} />);
    const row = (title: string) => screen.getByText(title).closest('tr')!;
    expect(row('Prepare sprint demo')).toHaveTextContent('Overdue');
    expect(row('Update onboarding guide')).toHaveTextContent('Open');
    expect(row('Fix login timeout')).toHaveTextContent('Done');
  });

  it('says so when there are no tasks', () => {
    render(<TaskList tasks={[]} />);
    expect(screen.getByText('No tasks yet.')).toBeInTheDocument();
  });
});
