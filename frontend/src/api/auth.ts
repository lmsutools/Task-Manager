import api from './client';
import type { AuthResponse, User } from '../types';

export const register = (username: string, email: string, password: string) =>
  api.post<AuthResponse>('/auth/register', { username, email, password });

export const login = (email: string, password: string) =>
  api.post<AuthResponse>('/auth/login', { email, password });

export const getProfile = () =>
  api.get<User>('/auth/me');
