import { apiClient } from './client';
import { Employee, CreateEmployeeDto, UpdateEmployeeDto, PagedResult } from '../types';

export const employeesApi = {
  getAll: async (page = 1, pageSize = 10, departmentId?: number, search?: string) => {
    const params = new URLSearchParams({
      page: page.toString(),
      pageSize: pageSize.toString(),
    });
    
    if (departmentId) params.append('departmentId', departmentId.toString());
    if (search) params.append('search', search);

    return apiClient.get<PagedResult<Employee>>(`/employees?${params}`);
  },

  getById: async (id: number) => {
    return apiClient.get<Employee>(`/employees/${id}`);
  },

  create: async (data: CreateEmployeeDto) => {
    return apiClient.post<Employee>('/employees', data);
  },

  update: async (id: number, data: UpdateEmployeeDto) => {
    return apiClient.put<Employee>(`/employees/${id}`, data);
  },

  delete: async (id: number) => {
    return apiClient.delete(`/employees/${id}`);
  },

  exportPdf: async (departmentId?: number, search?: string) => {
    const params = new URLSearchParams({ format: 'pdf' });
    if (departmentId) params.append('departmentId', departmentId.toString());
    if (search) params.append('search', search);
    
    return apiClient.downloadFile(`/employees/export?${params}`);
  },

  exportExcel: async (departmentId?: number, search?: string) => {
    const params = new URLSearchParams({ format: 'excel' });
    if (departmentId) params.append('departmentId', departmentId.toString());
    if (search) params.append('search', search);
    
    return apiClient.downloadFile(`/employees/export?${params}`);
  },
};

