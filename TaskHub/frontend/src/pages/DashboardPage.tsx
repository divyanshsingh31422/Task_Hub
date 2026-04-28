import React, { useState, useEffect } from 'react';
import { BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer, LineChart, Line, PieChart, Pie, Cell } from 'recharts';
import { analyticsAPI } from '../services/api';
import { AnalyticsData } from '../types';
import { TrendingUp, Clock, CheckCircle, Activity, Calendar } from 'lucide-react';

const DashboardPage: React.FC = () => {
  const [analyticsData, setAnalyticsData] = useState<AnalyticsData | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    const fetchAnalytics = async () => {
      try {
        const data = await analyticsAPI.getDashboardAnalytics();
        setAnalyticsData(data);
      } catch (err: any) {
        setError(err.response?.data?.message || 'Failed to load analytics data');
      } finally {
        setIsLoading(false);
      }
    };

    fetchAnalytics();
  }, []);

  if (isLoading) {
    return (
      <div className="flex items-center justify-center h-64">
        <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-primary-600"></div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="rounded-md bg-red-50 p-4">
        <div className="text-sm text-red-800">{error}</div>
      </div>
    );
  }

  if (!analyticsData) {
    return (
      <div className="text-center text-gray-500">
        No analytics data available
      </div>
    );
  }

  const COLORS = ['#3b82f6', '#10b981', '#f59e0b', '#ef4444'];

  const priorityData = [
    { name: 'Low', value: 5, color: '#10b981' },
    { name: 'Medium', value: 8, color: '#f59e0b' },
    { name: 'High', value: 3, color: '#ef4444' },
    { name: 'Critical', value: 1, color: '#dc2626' },
  ];

  return (
    <div className="space-y-6">
      {/* Header */}
      <div>
        <h1 className="text-2xl font-bold text-gray-900">TaskHub</h1>
        <p className="mt-1 text-sm text-gray-600">
          Welcome back! Here's your productivity overview.
        </p>
      </div>

      {/* Stats Cards */}
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
        <div className="bg-gradient-to-r from-green-400 to-green-600 rounded-xl shadow-lg p-6 transform hover:scale-105 transition-all duration-300 border-0">
          <div className="flex items-center">
            <div className="flex-shrink-0 bg-white rounded-full p-2">
              <CheckCircle className="h-8 w-8 text-green-500" />
            </div>
            <div className="ml-4">
              <p className="text-sm font-semibold text-green-800">Tasks Completed Today</p>
              <p className="text-3xl font-bold text-white">{analyticsData.tasksCompletedToday}</p>
            </div>
          </div>
        </div>

        <div className="bg-gradient-to-r from-blue-400 to-blue-600 rounded-xl shadow-lg p-6 transform hover:scale-105 transition-all duration-300 border-0">
          <div className="flex items-center">
            <div className="flex-shrink-0 bg-white rounded-full p-2">
              <Activity className="h-8 w-8 text-blue-500" />
            </div>
            <div className="ml-4">
              <p className="text-sm font-semibold text-blue-800">Active Tasks</p>
              <p className="text-3xl font-bold text-white">{analyticsData.totalActiveTasks}</p>
            </div>
          </div>
        </div>

        <div className="bg-gradient-to-r from-purple-400 to-purple-600 rounded-xl shadow-lg p-6 transform hover:scale-105 transition-all duration-300 border-0">
          <div className="flex items-center">
            <div className="flex-shrink-0 bg-white rounded-full p-2">
              <TrendingUp className="h-8 w-8 text-purple-500" />
            </div>
            <div className="ml-4">
              <p className="text-sm font-semibold text-purple-800">Most Productive Day</p>
              <p className="text-lg font-bold text-white">{analyticsData.mostProductiveDay.dayName}</p>
              <p className="text-sm text-purple-200">{analyticsData.mostProductiveDay.tasksCompleted} tasks</p>
            </div>
          </div>
        </div>

        <div className="bg-gradient-to-r from-orange-400 to-orange-600 rounded-xl shadow-lg p-6 transform hover:scale-105 transition-all duration-300 border-0">
          <div className="flex items-center">
            <div className="flex-shrink-0 bg-white rounded-full p-2">
              <Clock className="h-8 w-8 text-orange-500" />
            </div>
            <div className="ml-4">
              <p className="text-sm font-semibold text-orange-800">Avg Completion Time</p>
              <p className="text-lg font-bold text-white">
                {Math.round(analyticsData.mostProductiveDay.averageCompletionTime)} min
              </p>
            </div>
          </div>
        </div>
      </div>

      {/* Charts */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        {/* Weekly Productivity Chart */}
        <div className="bg-white rounded-xl shadow-lg p-6 border border-gray-200">
          <h3 className="text-lg font-semibold text-gray-900 mb-4 flex items-center">
            <span className="mr-2">📊</span>
            Weekly Productivity
          </h3>
          <ResponsiveContainer width="100%" height={300}>
            <BarChart data={analyticsData.weeklyProductivity.days}>
              <CartesianGrid strokeDasharray="3 3" stroke="#e5e7eb" />
              <XAxis dataKey="dayName" tick={{ fill: '#6b7280' }} />
              <YAxis tick={{ fill: '#6b7280' }} />
              <Tooltip contentStyle={{ backgroundColor: '#1f2937', border: 'none', borderRadius: '8px' }} />
              <Bar dataKey="tasksCompleted" fill="#3b82f6" radius={[8, 8, 0, 0]} />
            </BarChart>
          </ResponsiveContainer>
        </div>

        {/* Task Completion Trends */}
        <div className="bg-white rounded-xl shadow-lg p-6 border border-gray-200">
          <h3 className="text-lg font-semibold text-gray-900 mb-4 flex items-center">
            <span className="mr-2">📈</span>
            Completion Trends (7 Days)
          </h3>
          <ResponsiveContainer width="100%" height={300}>
            <LineChart data={analyticsData.completionTrends}>
              <CartesianGrid strokeDasharray="3 3" stroke="#e5e7eb" />
              <XAxis dataKey="period" tick={{ fill: '#6b7280' }} />
              <YAxis tick={{ fill: '#6b7280' }} />
              <Tooltip contentStyle={{ backgroundColor: '#1f2937', border: 'none', borderRadius: '8px' }} />
              <Line type="monotone" dataKey="tasksCompleted" stroke="#10b981" strokeWidth={3} dot={{ fill: '#10b981', r: 6 }} />
            </LineChart>
          </ResponsiveContainer>
        </div>

        {/* Priority Distribution */}
        <div className="bg-white rounded-xl shadow-lg p-6 border border-gray-200">
          <h3 className="text-lg font-semibold text-gray-900 mb-4 flex items-center">
            <span className="mr-2">🎯</span>
            Task Priority Distribution
          </h3>
          <ResponsiveContainer width="100%" height={300}>
            <PieChart>
              <Pie
                data={priorityData}
                cx="50%"
                cy="50%"
                labelLine={false}
                label={({ name, value }) => `${name}: ${value}`}
                outerRadius={80}
                fill="#8884d8"
                dataKey="value"
              >
                {priorityData.map((entry, index) => (
                  <Cell key={`cell-${index}`} fill={entry.color} />
                ))}
              </Pie>
              <Tooltip contentStyle={{ backgroundColor: '#1f2937', border: 'none', borderRadius: '8px' }} />
            </PieChart>
          </ResponsiveContainer>
        </div>

        {/* Recent Activity */}
        <div className="card">
          <h3 className="text-lg font-medium text-gray-900 mb-4">Recent Activity</h3>
          <div className="space-y-3">
            <div className="flex items-center space-x-3">
              <div className="flex-shrink-0">
                <Calendar className="h-5 w-5 text-gray-400" />
              </div>
              <div className="flex-1">
                <p className="text-sm text-gray-600">Today's Progress</p>
                <p className="text-lg font-medium text-gray-900">
                  {analyticsData.tasksCompletedToday} tasks completed
                </p>
              </div>
            </div>
            <div className="flex items-center space-x-3">
              <div className="flex-shrink-0">
                <TrendingUp className="h-5 w-5 text-gray-400" />
              </div>
              <div className="flex-1">
                <p className="text-sm text-gray-600">Weekly Average</p>
                <p className="text-lg font-medium text-gray-900">
                  {Math.round(analyticsData.weeklyProductivity.days.reduce((acc, day) => acc + day.tasksCompleted, 0) / 7)} tasks/day
                </p>
              </div>
            </div>
            <div className="flex items-center space-x-3">
              <div className="flex-shrink-0">
                <Clock className="h-5 w-5 text-gray-400" />
              </div>
              <div className="flex-1">
                <p className="text-sm text-gray-600">Total Time This Week</p>
                <p className="text-lg font-medium text-gray-900">
                  {Math.round(analyticsData.weeklyProductivity.days.reduce((acc, day) => 
                    acc + (parseInt(day.totalTimeSpent.split(':')[0]) * 60 + parseInt(day.totalTimeSpent.split(':')[1] || '0')), 0
                  ) / 60)} hours
                </p>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default DashboardPage;
