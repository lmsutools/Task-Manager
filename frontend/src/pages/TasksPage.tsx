import { useState, useEffect, useCallback } from 'react';
import toast from 'react-hot-toast';
import { getTasks, createTask, updateTask, deleteTask } from '../api/tasks';
import { TaskStatus, type Task, type CreateTaskPayload } from '../types';
import TaskCard from '../components/TaskCard';
import TaskForm from '../components/TaskForm';
import Modal from '../components/Modal';

const STATUS_COLUMNS = [
  { status: TaskStatus.Todo, label: 'Todo' },
  { status: TaskStatus.InProgress, label: 'In Progress' },
  { status: TaskStatus.Done, label: 'Done' },
];

export default function TasksPage() {
  const [tasks, setTasks] = useState<Task[]>([]);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [showCreate, setShowCreate] = useState(false);
  const [editTask, setEditTask] = useState<Task | null>(null);
  const [deleteConfirm, setDeleteConfirm] = useState<string | null>(null);

  const fetchTasks = useCallback(async () => {
    try {
      const { data } = await getTasks();
      setTasks(data);
    } catch {
      toast.error('Failed to load tasks');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => { fetchTasks(); }, [fetchTasks]);

  const handleCreate = async (payload: CreateTaskPayload) => {
    setSaving(true);
    try {
      const { data } = await createTask(payload);
      setTasks(prev => [data, ...prev]);
      setShowCreate(false);
      toast.success('Task created!');
    } catch (err: any) {
      const errors = err.response?.data?.errors;
      if (errors?.length) errors.forEach((e: string) => toast.error(e));
      else toast.error('Failed to create task');
    } finally {
      setSaving(false);
    }
  };

  const handleUpdate = async (payload: CreateTaskPayload) => {
    if (!editTask) return;
    setSaving(true);
    try {
      const { data } = await updateTask(editTask.id, payload);
      setTasks(prev => prev.map(t => t.id === data.id ? data : t));
      setEditTask(null);
      toast.success('Task updated!');
    } catch (err: any) {
      const errors = err.response?.data?.errors;
      if (errors?.length) errors.forEach((e: string) => toast.error(e));
      else toast.error('Failed to update task');
    } finally {
      setSaving(false);
    }
  };

  const handleDelete = async (id: string) => {
    try {
      await deleteTask(id);
      setTasks(prev => prev.filter(t => t.id !== id));
      setDeleteConfirm(null);
      toast.success('Task deleted');
    } catch {
      toast.error('Failed to delete task');
    }
  };

  const tasksByStatus = (status: TaskStatus) =>
    tasks.filter(t => t.status === status);

  if (loading) {
    return <div className="loading-screen"><div className="spinner" /></div>;
  }

  return (
    <div className="tasks-page">
      <div className="tasks-header">
        <h1>My Tasks</h1>
        <button className="btn btn-primary" onClick={() => setShowCreate(true)}>
          + New Task
        </button>
      </div>

      <div className="kanban-board">
        {STATUS_COLUMNS.map(({ status, label }) => (
          <div key={status} className="kanban-column">
            <div className="column-header">
              <span className="column-title">{label}</span>
              <span className="column-count">{tasksByStatus(status).length}</span>
            </div>
            <div className="column-body">
              {tasksByStatus(status).length === 0 ? (
                <div className="empty-column">No tasks</div>
              ) : (
                tasksByStatus(status).map(task => (
                  <TaskCard
                    key={task.id}
                    task={task}
                    onEdit={setEditTask}
                    onDelete={id => setDeleteConfirm(id)}
                  />
                ))
              )}
            </div>
          </div>
        ))}
      </div>

      {showCreate && (
        <Modal title="New Task" onClose={() => setShowCreate(false)}>
          <TaskForm
            onSubmit={handleCreate}
            onCancel={() => setShowCreate(false)}
            loading={saving}
          />
        </Modal>
      )}

      {editTask && (
        <Modal title="Edit Task" onClose={() => setEditTask(null)}>
          <TaskForm
            initial={editTask}
            onSubmit={handleUpdate}
            onCancel={() => setEditTask(null)}
            loading={saving}
          />
        </Modal>
      )}

      {deleteConfirm && (
        <Modal title="Delete Task" onClose={() => setDeleteConfirm(null)}>
          <div className="confirm-dialog">
            <p>Are you sure you want to delete this task? This cannot be undone.</p>
            <div className="form-actions">
              <button className="btn btn-secondary" onClick={() => setDeleteConfirm(null)}>
                Cancel
              </button>
              <button className="btn btn-danger" onClick={() => handleDelete(deleteConfirm)}>
                Delete
              </button>
            </div>
          </div>
        </Modal>
      )}
    </div>
  );
}
