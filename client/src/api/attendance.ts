import { apiClient } from './client';
import { Attendance, PagedResult } from '../types';

export const attendanceApi = {
  clock: async (employeeId: number) => {
    return apiClient.post<Attendance>('/attendance/clock', { employeeId });
  },

  getAll: async (page = 1, pageSize = 10, employeeId?: number, from?: string, to?: string) => {
    const params = new URLSearchParams({
      page: page.toString(),
      pageSize: pageSize.toString(),
    });
    
    if (employeeId) params.append('employeeId', employeeId.toString());
    if (from) params.append('from', from);
    if (to) params.append('to', to);

    return apiClient.get<PagedResult<Attendance>>(`/attendance?${params}`);
  },

  manualEntry: async (data: {
    employeeId: number;
    date: string;
    clockIn?: string;
    clockOut?: string;
    status: string;
    notes?: string;
  }) => {
    return apiClient.post<Attendance>('/attendance/manual', data);
  },

  exportPdf: async (employeeId?: number, from?: string, to?: string) => {
    const params = new URLSearchParams({ format: 'pdf' });
    if (employeeId) params.append('employeeId', employeeId.toString());
    if (from) params.append('from', from);
    if (to) params.append('to', to);
    
    return apiClient.downloadFile(`/attendance/export?${params}`);
  },

  exportExcel: async (employeeId?: number, from?: string, to?: string) => {
    const params = new URLSearchParams({ format: 'excel' });
    if (employeeId) params.append('employeeId', employeeId.toString());
    if (from) params.append('from', from);
    if (to) params.append('to', to);
    
    return apiClient.downloadFile(`/attendance/export?${params}`);
  },
};

