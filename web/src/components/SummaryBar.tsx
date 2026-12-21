// About this file:
// The three boxes at the top of the page: Total, Done and Overdue, from /api/tasks/summary.

import type { TaskSummary } from '../types';

export function SummaryBar({ summary }: { summary: TaskSummary }) {
  return (
    <section aria-label="Summary" className="summary">
      <div>
        <span>Total</span>
        <strong>{summary.total}</strong>
      </div>
      <div>
        <span>Done</span>
        <strong>{summary.done}</strong>
      </div>
      <div className="overdue">
        <span>Overdue</span>
        <strong>{summary.overdue}</strong>
      </div>
    </section>
  );
}
