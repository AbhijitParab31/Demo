// About this file:
// The table of tasks. StatusLabel shows Done, Overdue or Open from the task's fields;
// the API decides isOverdue. From step 4, a 'Mark done' button appears when onComplete is passed.

// The "copy this" component: typed props, text only, a stable key, an empty state.
import type { Task } from '../types';

export interface TaskListProps {
  tasks: Task[];
  onComplete?: (id: number) => void;
}

export function TaskList({ tasks, onComplete }: TaskListProps) {
  if (tasks.length === 0) {
    return <p>No tasks yet.</p>;
  }

  return (
    <table>
      <thead>
        <tr>
          <th scope="col">Task</th>
          <th scope="col">Due</th>
          <th scope="col">Status</th>
          {onComplete && <th scope="col">Action</th>}
        </tr>
      </thead>
      <tbody>
        {tasks.map((task) => (
          <tr key={task.id}>
            <td>{task.title}</td>
            <td>{task.dueDate}</td>
            <td>
              <StatusLabel task={task} />
            </td>
            {onComplete && (
              <td>
                {!task.done && <button onClick={() => onComplete(task.id)}>Mark done</button>}
              </td>
            )}
          </tr>
        ))}
      </tbody>
    </table>
  );
}

function StatusLabel({ task }: { task: Task }) {
  if (task.done) return <span className="label done">Done</span>;
  if (task.isOverdue) return <span className="label overdue">Overdue</span>;
  return <span className="label open">Open</span>;
}
