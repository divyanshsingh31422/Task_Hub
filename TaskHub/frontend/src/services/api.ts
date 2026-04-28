import axios from 'axios';
import { LoginRequest, RegisterRequest, AuthResponse, Task, TaskCreateRequest, TaskUpdateRequest, AnalyticsData } from '../types';

const API_BASE_URL = 'http://localhost:5000/api';

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Request interceptor to add JWT token
api.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem('token');
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error) => {
    return Promise.reject(error);
  }
);

// Response interceptor to handle token expiration
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      localStorage.removeItem('token');
      localStorage.removeItem('user');
      window.location.href = '/login';
    }
    return Promise.reject(error);
  }
);

export const authAPI = {
  login: async (data: LoginRequest): Promise<AuthResponse> => {
    const response = await api.post('/auth/login', data);
    return response.data;
  },

  register: async (data: RegisterRequest): Promise<AuthResponse> => {
    const response = await api.post('/auth/register', data);
    return response.data;
  },

  getCurrentUser: async () => {
    const response = await api.get('/auth/me');
    return response.data;
  },

  refreshToken: async (refreshToken: string) => {
    const response = await api.post('/auth/refresh', { refreshToken });
    return response.data;
  },
};

export const taskAPI = {
  getTasks: async (): Promise<Task[]> => {
    const response = await api.get('/task');
    return response.data;
  },

  getTask: async (id: number): Promise<Task> => {
    const response = await api.get(`/task/${id}`);
    return response.data;
  },

  createTask: async (data: TaskCreateRequest): Promise<Task> => {
    const response = await api.post('/task', data);
    return response.data;
  },

  updateTask: async (id: number, data: TaskUpdateRequest): Promise<Task> => {
    const response = await api.put(`/task/${id}`, data);
    return response.data;
  },

  deleteTask: async (id: number): Promise<void> => {
    await api.delete(`/task/${id}`);
  },

  startTask: async (id: number): Promise<Task> => {
    const response = await api.post(`/task/${id}/start`);
    return response.data;
  },

  completeTask: async (id: number): Promise<Task> => {
    const response = await api.post(`/task/${id}/complete`);
    return response.data;
  },
};

export const analyticsAPI = {
  getDashboardAnalytics: async (): Promise<AnalyticsData> => {
    const response = await api.get('/analytics/dashboard');
    return response.data;
  },
};

export default api;
