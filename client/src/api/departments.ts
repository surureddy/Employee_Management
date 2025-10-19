import { apiClient } from './client';
import { Department } from '../types';

export const departmentsApi = {
  getAll: async () => {
    return apiClient.get<Department[]>('/departments');
  },

  getById: async (id: number) => {
    return apiClient.get<Department>(`/departments/${id}`);
  },

  create: async (data: { name: string; managerId?: number }) => {
    return apiClient.post<Department>('/departments', data);
  },

  update: async (id: number, data: { name: string; managerId?: number }) => {
    return apiClient.put<Department>(`/departments/${id}`, data);
  },

  delete: async (id: number) => {
    return apiClient.delete(`/departments/${id}`);
  },
};

