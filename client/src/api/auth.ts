import { apiClient } from './client';
import { LoginRequest, LoginResponse } from '../types';

export const authApi = {
  login: async (data: LoginRequest) => {
    return apiClient.post<LoginResponse>('/auth/login', data);
  },

  refreshToken: async (token: string, refreshToken: string) => {
    return apiClient.post<LoginResponse>('/auth/refresh', { token, refreshToken });
  },
};

