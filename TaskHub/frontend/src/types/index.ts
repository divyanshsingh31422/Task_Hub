export interface User {
  id: number;
  username: string;
  email: string;
  role: string;
  createdAt: string;
  lastLoginAt?: string;
}

export interface Task {
  id: number;
  title: string;
  description?: string;
  status: 'Pending' | 'InProgress' | 'Completed' | 'Cancelled';
  priority: 'Low' | 'Medium' | 'High' | 'Critical';
  createdAt: string;
  startedAt?: string;
  completedAt?: string;
  duration?: string;
  userId: number;
}

export interface AuthResponse {
  token: string;
  refreshToken: string;
  expiration: string;
  user: User;
}

export interface LoginRequest {
  username: string;
  password: string;
}

export interface RegisterRequest {
  username: string;
  email: string;
  password: string;
}

export interface TaskCreateRequest {
  title: string;
  description?: string;
  priority: 'Low' | 'Medium' | 'High' | 'Critical';
}

export interface TaskUpdateRequest {
  title?: string;
  description?: string;
  status?: 'Pending' | 'InProgress' | 'Completed' | 'Cancelled';
  priority?: 'Low' | 'Medium' | 'High' | 'Critical';
}

export interface AnalyticsData {
  tasksCompletedToday: number;
  totalActiveTasks: number;
  weeklyProductivity: WeeklyProductivityData;
  mostProductiveDay: MostProductiveDay;
  completionTrends: TaskCompletionTrend[];
}

export interface WeeklyProductivityData {
  days: DayProductivity[];
}

export interface DayProductivity {
  dayName: string;
  tasksCompleted: number;
  totalTimeSpent: string;
}

export interface MostProductiveDay {
  dayName: string;
  tasksCompleted: number;
  averageCompletionTime: number;
}

export interface TaskCompletionTrend {
  period: string;
  tasksCompleted: number;
  averageCompletionTime: string;
}
