import React, { useEffect, useState } from 'react';
import { useForm } from 'react-hook-form';
import { attendanceApi } from '../api/attendance';
import { employeesApi } from '../api/employees';
import { Attendance as AttendanceType, Employee } from '../types';
import { Toast } from '../components/Toast';
import { useAuth } from '../context/AuthContext';

const Attendance = () => {
  const { user } = useAuth();
  const [attendance, setAttendance] = useState<AttendanceType[]>([]);
  const [employees, setEmployees] = useState<Employee[]>([]);
  const [loading, setLoading] = useState(true);
  const [showManualModal, setShowManualModal] = useState(false);
  const [toast, setToast] = useState<{ message: string; type: 'success' | 'error' } | null>(null);
  const [page, setPage] = useState(1);
  const [totalPages, setTotalPages] = useState(1);
  const [filters, setFilters] = useState({
    employeeId: '',
    from: '',
    to: '',
  });

  const { register, handleSubmit, reset, formState: { errors } } = useForm();

  useEffect(() => {
    loadAttendance();
    loadEmployees();
  }, [page, filters]);

  const loadAttendance = async () => {
    setLoading(true);
    try {
      const employeeId = filters.employeeId ? parseInt(filters.employeeId) : undefined;
      const response = await attendanceApi.getAll(
        page,
        10,
        employeeId,
        filters.from || undefined,
        filters.to || undefined
      );
      if (response.success && response.data) {
        setAttendance(response.data.items);
        setTotalPages(response.data.totalPages);
      }
    } catch (error) {
      showToast('Failed to load attendance', 'error');
    } finally {
      setLoading(false);
    }
  };

  const loadEmployees = async () => {
    try {
      const response = await employeesApi.getAll(1, 1000);
      if (response.success && response.data) {
        setEmployees(response.data.items);
      }
    } catch (error) {
      console.error('Failed to load employees', error);
    }
  };

  const showToast = (message: string, type: 'success' | 'error') => {
    setToast({ message, type });
  };

  const handleClock = async (employeeId: number) => {
    try {
      const response = await attendanceApi.clock(employeeId);
      if (response.success) {
        showToast('Clock action successful', 'success');
        loadAttendance();
      } else {
        showToast(response.error?.message || 'Clock action failed', 'error');
      }
    } catch (error) {
      showToast('An error occurred', 'error');
    }
  };

  const openManualModal = () => {
    reset({});
    setShowManualModal(true);
  };

  const closeManualModal = () => {
    setShowManualModal(false);
    reset({});
  };

  const onManualSubmit = async (data: any) => {
    try {
      const payload = {
        employeeId: parseInt(data.employeeId),
        date: data.date,
        clockIn: data.clockIn ? `${data.date}T${data.clockIn}:00Z` : undefined,
        clockOut: data.clockOut ? `${data.date}T${data.clockOut}:00Z` : undefined,
        status: data.status,
        notes: data.notes,
      };

      const response = await attendanceApi.manualEntry(payload);
      if (response.success) {
        showToast('Manual attendance recorded successfully', 'success');
        loadAttendance();
        closeManualModal();
      } else {
        showToast(response.error?.message || 'Failed to record attendance', 'error');
      }
    } catch (error) {
      showToast('An error occurred', 'error');
    }
  };

  const handleExport = async (format: 'pdf' | 'excel') => {
    try {
      const employeeId = filters.employeeId ? parseInt(filters.employeeId) : undefined;
      const blob = format === 'pdf'
        ? await attendanceApi.exportPdf(employeeId, filters.from, filters.to)
        : await attendanceApi.exportExcel(employeeId, filters.from, filters.to);

      const url = window.URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = `attendance_${new Date().toISOString().split('T')[0]}.${format === 'pdf' ? 'pdf' : 'xlsx'}`;
      document.body.appendChild(a);
      a.click();
      window.URL.revokeObjectURL(url);
      document.body.removeChild(a);

      showToast(`Exported to ${format.toUpperCase()} successfully`, 'success');
    } catch (error) {
      showToast(`Failed to export to ${format.toUpperCase()}`, 'error');
    }
  };

  const isHROrAdmin = user?.role === 'Admin' || user?.role === 'HR';

  return (
    <div>
      <div className="d-flex justify-content-between align-items-center mb-4">
        <h2>Attendance</h2>
        <div>
          <button className="btn btn-outline-primary me-2" onClick={() => handleExport('pdf')}>
            Export PDF
          </button>
          <button className="btn btn-outline-success me-2" onClick={() => handleExport('excel')}>
            Export Excel
          </button>
          {isHROrAdmin && (
            <button className="btn btn-primary" onClick={openManualModal}>
              Manual Entry
            </button>
          )}
        </div>
      </div>

      <div className="card mb-4">
        <div className="card-body">
          <div className="row g-3">
            <div className="col-md-4">
              <label className="form-label">Employee</label>
              <select
                className="form-select"
                value={filters.employeeId}
                onChange={(e) => setFilters({ ...filters, employeeId: e.target.value })}
              >
                <option value="">All Employees</option>
                {employees.map((emp) => (
                  <option key={emp.id} value={emp.id}>
                    {emp.firstName} {emp.lastName}
                  </option>
                ))}
              </select>
            </div>
            <div className="col-md-3">
              <label className="form-label">From Date</label>
              <input
                type="date"
                className="form-control"
                value={filters.from}
                onChange={(e) => setFilters({ ...filters, from: e.target.value })}
              />
            </div>
            <div className="col-md-3">
              <label className="form-label">To Date</label>
              <input
                type="date"
                className="form-control"
                value={filters.to}
                onChange={(e) => setFilters({ ...filters, to: e.target.value })}
              />
            </div>
            <div className="col-md-2 d-flex align-items-end">
              <button className="btn btn-secondary w-100" onClick={loadAttendance}>
                Apply Filters
              </button>
            </div>
          </div>
        </div>
      </div>

      {loading ? (
        <div className="text-center">
          <div className="spinner-border" role="status">
            <span className="visually-hidden">Loading...</span>
          </div>
        </div>
      ) : (
        <>
          <div className="table-responsive">
            <table className="table table-hover bg-white">
              <thead className="table-light">
                <tr>
                  <th>Employee</th>
                  <th>Date</th>
                  <th>Clock In</th>
                  <th>Clock Out</th>
                  <th>Hours</th>
                  <th>Status</th>
                  <th>Notes</th>
                  <th>Actions</th>
                </tr>
              </thead>
              <tbody>
                {attendance.map((record) => (
                  <tr key={record.id}>
                    <td>{record.employeeName}</td>
                    <td>{new Date(record.date).toLocaleDateString()}</td>
                    <td>
                      {record.clockIn
                        ? new Date(record.clockIn).toLocaleTimeString('en-US', {
                            hour: '2-digit',
                            minute: '2-digit',
                          })
                        : '-'}
                    </td>
                    <td>
                      {record.clockOut
                        ? new Date(record.clockOut).toLocaleTimeString('en-US', {
                            hour: '2-digit',
                            minute: '2-digit',
                          })
                        : '-'}
                    </td>
                    <td>{record.hoursWorked?.toFixed(2) || '-'}</td>
                    <td>
                      <span className={`badge bg-${record.status === 'Present' ? 'success' : 'danger'}`}>
                        {record.status}
                      </span>
                    </td>
                    <td>{record.notes || '-'}</td>
                    <td>
                      {!record.clockOut && record.status === 'Present' && (
                        <button
                          className="btn btn-sm btn-outline-primary"
                          onClick={() => handleClock(record.employeeId)}
                        >
                          Clock Out
                        </button>
                      )}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>

          <nav>
            <ul className="pagination justify-content-center">
              <li className={`page-item ${page === 1 ? 'disabled' : ''}`}>
                <button className="page-link" onClick={() => setPage(page - 1)}>
                  Previous
                </button>
              </li>
              {Array.from({ length: totalPages }, (_, i) => i + 1).map((p) => (
                <li key={p} className={`page-item ${page === p ? 'active' : ''}`}>
                  <button className="page-link" onClick={() => setPage(p)}>
                    {p}
                  </button>
                </li>
              ))}
              <li className={`page-item ${page === totalPages ? 'disabled' : ''}`}>
                <button className="page-link" onClick={() => setPage(page + 1)}>
                  Next
                </button>
              </li>
            </ul>
          </nav>
        </>
      )}

      {/* Manual Entry Modal */}
      {showManualModal && (
        <div className="modal show d-block" tabIndex={-1} style={{ backgroundColor: 'rgba(0,0,0,0.5)' }}>
          <div className="modal-dialog">
            <div className="modal-content">
              <div className="modal-header">
                <h5 className="modal-title">Manual Attendance Entry</h5>
                <button type="button" className="btn-close" onClick={closeManualModal}></button>
              </div>
              <form onSubmit={handleSubmit(onManualSubmit)}>
                <div className="modal-body">
                  <div className="mb-3">
                    <label className="form-label">Employee *</label>
                    <select
                      className={`form-select ${errors.employeeId ? 'is-invalid' : ''}`}
                      {...register('employeeId', { required: 'Employee is required' })}
                    >
                      <option value="">Select Employee</option>
                      {employees.map((emp) => (
                        <option key={emp.id} value={emp.id}>
                          {emp.firstName} {emp.lastName}
                        </option>
                      ))}
                    </select>
                    {errors.employeeId && (
                      <div className="invalid-feedback">{errors.employeeId.message as string}</div>
                    )}
                  </div>
                  <div className="mb-3">
                    <label className="form-label">Date *</label>
                    <input
                      type="date"
                      className={`form-control ${errors.date ? 'is-invalid' : ''}`}
                      {...register('date', { required: 'Date is required' })}
                    />
                    {errors.date && (
                      <div className="invalid-feedback">{errors.date.message as string}</div>
                    )}
                  </div>
                  <div className="mb-3">
                    <label className="form-label">Clock In</label>
                    <input type="time" className="form-control" {...register('clockIn')} />
                  </div>
                  <div className="mb-3">
                    <label className="form-label">Clock Out</label>
                    <input type="time" className="form-control" {...register('clockOut')} />
                  </div>
                  <div className="mb-3">
                    <label className="form-label">Status *</label>
                    <select
                      className={`form-select ${errors.status ? 'is-invalid' : ''}`}
                      {...register('status', { required: 'Status is required' })}
                    >
                      <option value="">Select Status</option>
                      <option value="Present">Present</option>
                      <option value="Absent">Absent</option>
                      <option value="Leave">Leave</option>
                      <option value="HalfDay">Half Day</option>
                    </select>
                    {errors.status && (
                      <div className="invalid-feedback">{errors.status.message as string}</div>
                    )}
                  </div>
                  <div className="mb-3">
                    <label className="form-label">Notes</label>
                    <textarea className="form-control" rows={3} {...register('notes')}></textarea>
                  </div>
                </div>
                <div className="modal-footer">
                  <button type="button" className="btn btn-secondary" onClick={closeManualModal}>
                    Cancel
                  </button>
                  <button type="submit" className="btn btn-primary">
                    Save
                  </button>
                </div>
              </form>
            </div>
          </div>
        </div>
      )}

      {/* Toast */}
      {toast && (
        <div className="toast-container">
          <Toast
            message={toast.message}
            type={toast.type}
            onClose={() => setToast(null)}
          />
        </div>
      )}
    </div>
  );
};

export default Attendance;

