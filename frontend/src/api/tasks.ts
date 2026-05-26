import api from './client';
import type { Task, CreateTaskPayload, UpdateTaskPayload } from '../types';

export const getTasks = () =>
  api.get<Task[]>('/tasks');

export const getTask = (id: string) =>
  api.get<Task>(`/tasks/${id}`);

export const createTask = (data: CreateTaskPayload) =>
  api.post<Task>('/tasks', data);

export const updateTask = (id: string, data: UpdateTaskPayload) =>
  api.put<Task>(`/tasks/${id}`, data);

export const deleteTask = (id: string) =>
  api.delete(`/tasks/${id}`);
