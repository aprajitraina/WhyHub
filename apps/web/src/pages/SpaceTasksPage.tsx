import { useEffect, useMemo, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { spacesApi, tasksApi, type BoardTask, type SpaceMember, type TaskStatus } from '../lib/api';
import { getTokens, isAuthenticated } from '../lib/auth-storage';

const COLUMNS: { status: TaskStatus; label: string }[] = [
  { status: 'Todo', label: 'To do' },
  { status: 'InProgress', label: 'In progress' },
  { status: 'Done', label: 'Done' },
];

export function SpaceTasksPage() {
  const { spaceId } = useParams();
  const navigate = useNavigate();
  const [spaceName, setSpaceName] = useState('');
  const [canCreate, setCanCreate] = useState(true);
  const [tasks, setTasks] = useState<BoardTask[]>([]);
  const [members, setMembers] = useState<SpaceMember[]>([]);
  const [newTitle, setNewTitle] = useState('');
  const [selectedTask, setSelectedTask] = useState<BoardTask | null>(null);
  const [draggedTaskId, setDraggedTaskId] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);

  const tasksByColumn = useMemo(() => {
    const grouped: Record<TaskStatus, BoardTask[]> = {
      Todo: [],
      InProgress: [],
      Done: [],
    };

    for (const task of tasks) {
      grouped[task.status].push(task);
    }

    for (const status of Object.keys(grouped) as TaskStatus[]) {
      grouped[status].sort((left, right) => left.sortOrder - right.sortOrder);
    }

    return grouped;
  }, [tasks]);

  useEffect(() => {
    if (!isAuthenticated() || !spaceId) {
      navigate('/login');
      return;
    }

    const tokens = getTokens();
    if (!tokens) {
      return;
    }

    void load(tokens.accessToken);
  }, [navigate, spaceId]);

  async function load(accessToken: string) {
    if (!spaceId) {
      return;
    }

    try {
      const [space, taskData, memberData] = await Promise.all([
        spacesApi.get(accessToken, spaceId),
        tasksApi.list(accessToken, spaceId),
        spacesApi.listMembers(accessToken, spaceId),
      ]);

      setSpaceName(space.name);
      setCanCreate(space.currentUserRole !== 'Guest');
      setTasks(taskData);
      setMembers(memberData);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to load tasks');
    }
  }

  async function createTask(event: React.FormEvent) {
    event.preventDefault();
    const tokens = getTokens();
    if (!tokens || !spaceId || !newTitle.trim() || !canCreate) {
      return;
    }

    setError(null);
    try {
      const task = await tasksApi.create(tokens.accessToken, spaceId, { title: newTitle.trim() });
      setTasks((current) => [...current, task]);
      setNewTitle('');
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to create task');
    }
  }

  async function handleDrop(status: TaskStatus, index: number) {
    const tokens = getTokens();
    if (!tokens || !spaceId || !draggedTaskId) {
      return;
    }

    setError(null);
    try {
      const moved = await tasksApi.move(tokens.accessToken, spaceId, draggedTaskId, { status, sortOrder: index });
      setTasks((current) => current.map((task) => (task.id === moved.id ? moved : task)));
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to move task');
    } finally {
      setDraggedTaskId(null);
    }
  }

  async function saveSelectedTask() {
    const tokens = getTokens();
    if (!tokens || !spaceId || !selectedTask) {
      return;
    }

    setError(null);
    try {
      const updated = await tasksApi.update(tokens.accessToken, spaceId, selectedTask.id, selectedTask);
      setTasks((current) => current.map((task) => (task.id === updated.id ? updated : task)));
      setSelectedTask(updated);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to update task');
    }
  }

  return (
    <div className="mx-auto max-w-6xl px-6 py-10">
      <div className="mb-8 flex items-center justify-between">
        <div>
          <h1 className="text-3xl font-semibold text-white">{spaceName || 'Tasks'}</h1>
          <p className="text-slate-400">Shared Kanban board</p>
        </div>
        <Link to={`/spaces/${spaceId}`} className="text-sm text-blue-300 hover:text-blue-200">
          Space settings
        </Link>
      </div>

      {error ? <p className="mb-4 text-sm text-red-300">{error}</p> : null}

      {canCreate ? (
        <form onSubmit={createTask} className="mb-8 flex gap-3">
          <input
            value={newTitle}
            onChange={(event) => setNewTitle(event.target.value)}
            placeholder="New task title"
            className="flex-1 rounded-xl border border-white/10 bg-slate-950/60 px-4 py-3 text-white"
            required
          />
          <button type="submit" className="rounded-xl bg-blue-500 px-5 py-3 font-medium text-white hover:bg-blue-400">
            Add task
          </button>
        </form>
      ) : null}

      <div className="grid gap-4 md:grid-cols-3">
        {COLUMNS.map((column) => (
          <section
            key={column.status}
            className="rounded-2xl border border-white/10 bg-white/5 p-4"
            onDragOver={(event) => event.preventDefault()}
            onDrop={(event) => {
              event.preventDefault();
              void handleDrop(column.status, tasksByColumn[column.status].length);
            }}
          >
            <h2 className="mb-4 text-sm font-semibold uppercase tracking-wide text-slate-300">{column.label}</h2>
            <ul className="space-y-3">
              {tasksByColumn[column.status].map((task, index) => (
                <li key={task.id}>
                  <button
                    type="button"
                    draggable={canCreate}
                    onDragStart={() => setDraggedTaskId(task.id)}
                    onDragOver={(event) => event.preventDefault()}
                    onDrop={(event) => {
                      event.preventDefault();
                      event.stopPropagation();
                      void handleDrop(column.status, index);
                    }}
                    onClick={() => setSelectedTask(task)}
                    className="w-full rounded-xl border border-white/10 bg-slate-950/60 px-4 py-3 text-left hover:border-blue-400/40"
                  >
                    <div className="font-medium text-white">{task.title}</div>
                    <div className="mt-1 text-xs text-slate-400">
                      {task.priority !== 'None' ? `${task.priority} · ` : ''}
                      {task.assigneeDisplayName ?? 'Unassigned'}
                      {task.dueDate ? ` · due ${task.dueDate}` : ''}
                    </div>
                  </button>
                </li>
              ))}
            </ul>
          </section>
        ))}
      </div>

      {selectedTask ? (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/60 px-4">
          <div className="w-full max-w-lg rounded-2xl border border-white/10 bg-slate-950 p-6">
            <h3 className="text-lg font-semibold text-white">Edit task</h3>
            <div className="mt-4 space-y-3">
              <input
                value={selectedTask.title}
                onChange={(event) => setSelectedTask({ ...selectedTask, title: event.target.value })}
                className="w-full rounded-xl border border-white/10 bg-slate-900 px-4 py-3 text-white"
              />
              <textarea
                value={selectedTask.description ?? ''}
                onChange={(event) => setSelectedTask({ ...selectedTask, description: event.target.value })}
                className="min-h-[120px] w-full rounded-xl border border-white/10 bg-slate-900 px-4 py-3 text-white"
                placeholder="Description"
              />
              <select
                value={selectedTask.priority}
                onChange={(event) =>
                  setSelectedTask({ ...selectedTask, priority: event.target.value as BoardTask['priority'] })
                }
                className="w-full rounded-xl border border-white/10 bg-slate-900 px-4 py-3 text-white"
              >
                <option value="None">No priority</option>
                <option value="Low">Low</option>
                <option value="Medium">Medium</option>
                <option value="High">High</option>
              </select>
              <select
                value={selectedTask.assigneeId ?? ''}
                onChange={(event) =>
                  setSelectedTask({
                    ...selectedTask,
                    assigneeId: event.target.value || null,
                    assigneeDisplayName:
                      members.find((member) => member.userId === event.target.value)?.displayName ?? null,
                  })
                }
                className="w-full rounded-xl border border-white/10 bg-slate-900 px-4 py-3 text-white"
              >
                <option value="">Unassigned</option>
                {members.map((member) => (
                  <option key={member.userId} value={member.userId}>
                    {member.displayName}
                  </option>
                ))}
              </select>
              <input
                type="date"
                value={selectedTask.dueDate ?? ''}
                onChange={(event) => setSelectedTask({ ...selectedTask, dueDate: event.target.value || null })}
                className="w-full rounded-xl border border-white/10 bg-slate-900 px-4 py-3 text-white"
              />
            </div>
            <div className="mt-6 flex justify-end gap-3">
              <button
                type="button"
                onClick={() => setSelectedTask(null)}
                className="rounded-xl border border-white/10 px-4 py-2 text-slate-200"
              >
                Close
              </button>
              <button
                type="button"
                onClick={() => void saveSelectedTask()}
                className="rounded-xl bg-blue-500 px-4 py-2 font-medium text-white hover:bg-blue-400"
              >
                Save
              </button>
            </div>
          </div>
        </div>
      ) : null}
    </div>
  );
}
