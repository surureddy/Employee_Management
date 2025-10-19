export interface User {
  id: number;
  email: string;
  fullName: string;
  role: string;
  isActive: boolean;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  refreshToken: string;
  user: User;
}

export interface ApiResponse<T> {
  success: boolean;
  data?: T;
  error?: {
    code: string;
    message: string;
    validationErrors?: Record<string, string[]>;
  };
}

export interface Employee {
  id: number;
  employeeCode: string;
  firstName: string;
  lastName: string;
  email: string;
  phone: string;
  departmentId?: number;
  departmentName?: string;
  jobTitle: string;
  dateOfJoining: string;
  salary: number;
  address?: string;
  isActive: boolean;
}

export interface CreateEmployeeDto {
  firstName: string;
  lastName: string;
  email: string;
  phone: string;
  departmentId?: number;
  jobTitle: string;
  dateOfJoining: string;
  salary: number;
  address?: string;
}

export interface UpdateEmployeeDto extends CreateEmployeeDto {
  isActive: boolean;
}

export interface Department {
  id: number;
  name: string;
  managerId?: number;
  managerName?: string;
  createdAt: string;
}

export interface Attendance {
  id: number;
  employeeId: number;
  employeeName?: string;
  date: string;
  clockIn?: string;
  clockOut?: string;
  hoursWorked?: number;
  status: string;
  notes?: string;
}

export interface SalaryRecord {
  id: number;
  employeeId: number;
  employeeName?: string;
  month: string;
  basic: number;
  allowances: number;
  deductions: number;
  netPay: number;
  paidOn?: string;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

