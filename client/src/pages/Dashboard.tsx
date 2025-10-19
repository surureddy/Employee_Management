import React, { useEffect, useState } from 'react';
import { employeesApi } from '../api/employees';
import { departmentsApi } from '../api/departments';
import { attendanceApi } from '../api/attendance';

const Dashboard = () => {
  const [stats, setStats] = useState({
    totalEmployees: 0,
    totalDepartments: 0,
    presentToday: 0,
    absentToday: 0,
  });
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    loadDashboardData();
  }, []);

  const loadDashboardData = async () => {
    try {
      const today = new Date().toISOString().split('T')[0];
      
      const [employeesRes, departmentsRes, attendanceRes] = await Promise.all([
        employeesApi.getAll(1, 1000),
        departmentsApi.getAll(),
        attendanceApi.getAll(1, 1000, undefined, today, today),
      ]);

      const presentCount = attendanceRes.data?.items.filter(a => a.status === 'Present').length || 0;
      const totalEmployees = employeesRes.data?.totalCount || 0;

      setStats({
        totalEmployees,
        totalDepartments: departmentsRes.data?.length || 0,
        presentToday: presentCount,
        absentToday: totalEmployees - presentCount,
      });
    } catch (error) {
      console.error('Failed to load dashboard data', error);
    } finally {
      setLoading(false);
    }
  };

  if (loading) {
    return (
      <div className="d-flex justify-content-center">
        <div className="spinner-border" role="status">
          <span className="visually-hidden">Loading...</span>
        </div>
      </div>
    );
  }

  return (
    <div>
      <h2 className="mb-4">Dashboard</h2>

      <div className="row g-4">
        <div className="col-md-3">
          <div className="card stat-card">
            <div className="card-body">
              <h6 className="card-subtitle mb-2 text-muted">Total Employees</h6>
              <h2 className="card-title">{stats.totalEmployees}</h2>
            </div>
          </div>
        </div>

        <div className="col-md-3">
          <div className="card stat-card success">
            <div className="card-body">
              <h6 className="card-subtitle mb-2 text-muted">Present Today</h6>
              <h2 className="card-title text-success">{stats.presentToday}</h2>
            </div>
          </div>
        </div>

        <div className="col-md-3">
          <div className="card stat-card danger">
            <div className="card-body">
              <h6 className="card-subtitle mb-2 text-muted">Absent Today</h6>
              <h2 className="card-title text-danger">{stats.absentToday}</h2>
            </div>
          </div>
        </div>

        <div className="col-md-3">
          <div className="card stat-card warning">
            <div className="card-body">
              <h6 className="card-subtitle mb-2 text-muted">Departments</h6>
              <h2 className="card-title text-warning">{stats.totalDepartments}</h2>
            </div>
          </div>
        </div>
      </div>

      <div className="row mt-4">
        <div className="col-12">
          <div className="card">
            <div className="card-body">
              <h5 className="card-title">Welcome to Employee Management System</h5>
              <p className="card-text">
                Use the navigation menu on the left to manage employees, departments, attendance, and generate reports.
              </p>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default Dashboard;

