import React, { useState } from 'react';
import { employeesApi } from '../api/employees';
import { attendanceApi } from '../api/attendance';
import { Toast } from '../components/Toast';

const Reports = () => {
  const [toast, setToast] = useState<{ message: string; type: 'success' | 'error' } | null>(null);
  const [filters, setFilters] = useState({
    from: '',
    to: '',
  });

  const showToast = (message: string, type: 'success' | 'error') => {
    setToast({ message, type });
  };

  const downloadFile = (blob: Blob, filename: string) => {
    const url = window.URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = filename;
    document.body.appendChild(a);
    a.click();
    window.URL.revokeObjectURL(url);
    document.body.removeChild(a);
  };

  const handleEmployeeReportPdf = async () => {
    try {
      const blob = await employeesApi.exportPdf();
      downloadFile(blob, `employee_directory_${new Date().toISOString().split('T')[0]}.pdf`);
      showToast('Employee directory PDF generated successfully', 'success');
    } catch (error) {
      showToast('Failed to generate employee directory PDF', 'error');
    }
  };

  const handleEmployeeReportExcel = async () => {
    try {
      const blob = await employeesApi.exportExcel();
      downloadFile(blob, `employee_directory_${new Date().toISOString().split('T')[0]}.xlsx`);
      showToast('Employee directory Excel generated successfully', 'success');
    } catch (error) {
      showToast('Failed to generate employee directory Excel', 'error');
    }
  };

  const handleAttendanceReportPdf = async () => {
    try {
      const blob = await attendanceApi.exportPdf(undefined, filters.from, filters.to);
      downloadFile(blob, `attendance_report_${new Date().toISOString().split('T')[0]}.pdf`);
      showToast('Attendance report PDF generated successfully', 'success');
    } catch (error) {
      showToast('Failed to generate attendance report PDF', 'error');
    }
  };

  const handleAttendanceReportExcel = async () => {
    try {
      const blob = await attendanceApi.exportExcel(undefined, filters.from, filters.to);
      downloadFile(blob, `attendance_report_${new Date().toISOString().split('T')[0]}.xlsx`);
      showToast('Attendance report Excel generated successfully', 'success');
    } catch (error) {
      showToast('Failed to generate attendance report Excel', 'error');
    }
  };

  return (
    <div>
      <h2 className="mb-4">Reports</h2>

      <div className="row g-4">
        {/* Employee Directory Report */}
        <div className="col-md-6">
          <div className="card">
            <div className="card-body">
              <h5 className="card-title">Employee Directory</h5>
              <p className="card-text">
                Generate a comprehensive report of all employees with their details including
                department, job title, and contact information.
              </p>
              <div className="d-flex gap-2">
                <button className="btn btn-outline-primary" onClick={handleEmployeeReportPdf}>
                  Download PDF
                </button>
                <button className="btn btn-outline-success" onClick={handleEmployeeReportExcel}>
                  Download Excel
                </button>
              </div>
            </div>
          </div>
        </div>

        {/* Attendance Report */}
        <div className="col-md-6">
          <div className="card">
            <div className="card-body">
              <h5 className="card-title">Attendance Report</h5>
              <p className="card-text">
                Generate attendance reports for all employees with clock-in/out times and
                hours worked.
              </p>
              <div className="mb-3">
                <label className="form-label">From Date</label>
                <input
                  type="date"
                  className="form-control"
                  value={filters.from}
                  onChange={(e) => setFilters({ ...filters, from: e.target.value })}
                />
              </div>
              <div className="mb-3">
                <label className="form-label">To Date</label>
                <input
                  type="date"
                  className="form-control"
                  value={filters.to}
                  onChange={(e) => setFilters({ ...filters, to: e.target.value })}
                />
              </div>
              <div className="d-flex gap-2">
                <button className="btn btn-outline-primary" onClick={handleAttendanceReportPdf}>
                  Download PDF
                </button>
                <button className="btn btn-outline-success" onClick={handleAttendanceReportExcel}>
                  Download Excel
                </button>
              </div>
            </div>
          </div>
        </div>

       
      </div>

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

export default Reports;

