import { TaskStatus, type Task } from '../types';

interface Props {
  task: Task;
  onEdit: (task: Task) => void;
  onDelete: (id: string) => void;
}

const STATUS_CLASS: Record<TaskStatus, string> = {
  [TaskStatus.Todo]: 'status-todo',
  [TaskStatus.InProgress]: 'status-inprogress',
  [TaskStatus.Done]: 'status-done',
};

function formatDate(iso: string) {
  return new Date(iso).toLocaleDateString('en-US', {
    year: 'numeric', month: 'short', day: 'numeric',
  });
}

function isDueOverdue(iso: string, status: TaskStatus) {
  return status !== TaskStatus.Done && new Date(iso) < new Date();
}

export default function TaskCard({ task, onEdit, onDelete }: Props) {
  const overdue = isDueOverdue(task.dueDate, task.status);

  return (
    <div className={`task-card ${overdue ? 'task-overdue' : ''}`}>
      <div className="task-card-header">
        <span className={`status-badge ${STATUS_CLASS[task.status]}`}>
          {task.statusName}
        </span>
        <span className={`due-date ${overdue ? 'overdue' : ''}`}>
          {overdue ? 'Overdue · ' : ''}{formatDate(task.dueDate)}
        </span>
      </div>
      <h3 className="task-title">{task.title}</h3>
      <p className="task-description">{task.description}</p>
      <div className="task-card-footer">
        <button className="btn btn-sm btn-secondary" onClick={() => onEdit(task)}>
          Edit
        </button>
        <button className="btn btn-sm btn-danger" onClick={() => onDelete(task.id)}>
          Delete
        </button>
      </div>
    </div>
  );
}
