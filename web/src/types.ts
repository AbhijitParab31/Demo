/** A task, as the .NET API returns it. Made-up data only. */
export interface Task {
  id: number;
  title: string;
  dueDate: string; // for example "2026-12-31"
  done: boolean;
  isOverdue: boolean;
}

/** The three numbers at the top of the page. */
export interface TaskSummary {
  total: number;
  done: number;
  overdue: number;
}
