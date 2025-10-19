import React, { useEffect, useState } from 'react';
import { useForm } from 'react-hook-form';
import { employeesApi } from '../api/employees';
import { departmentsApi } from '../api/departments';
import { Employee, CreateEmployeeDto, UpdateEmployeeDto, Department } from '../types';
import { Toast } from '../components/Toast';

const Employees = () => {
  const [employees, setEmployees] = useState<Employee[]>([]);
  const [departments, setDepartments] = useState<Department[]>([]);
  const [loading, setLoading] = useState(true);
  const [showModal, setShowModal] = useState(false);
  const [editingEmployee, setEditingEmployee] = useState<Employee | null>(null);
  const [toast, setToast] = useState<{ message: string; type: 'success' | 'error' } | null>(null);
  const [page, setPage] = useState(1);
  const [totalPages, setTotalPages] = useState(1);
  const [search, setSearch] = useState('');

  const { register, handleSubmit, reset, formState: { errors } } = useForm<CreateEmployeeDto>();

  useEffect(() => {
    loadEmployees();
    loadDepartments();
  }, [page, search]);

  const loadEmployees = async () => {
    setLoading(true);
    try {
      const response = await employeesApi.getAll(page, 10, undefined, search);
      if (response.success && response.data) {
        setEmployees(response.data.items);
        setTotalPages(response.data.totalPages);
      }
    } catch (error) {
      showToast('Failed to load employees', 'error');
    } finally {
      setLoading(false);
    }
  };

  const loadDepartments = async () => {
    try {
      const response = await departmentsApi.getAll();
      if (response.success && response.data) {
        setDepartments(response.data);
      }
    } catch (error) {
      console.error('Failed to load departments', error);
    }
  };

  const showToast = (message: string, type: 'success' | 'error') => {
    setToast({ message, type });
  };

  const openModal = (employee?: Employee) => {
    if (employee) {
      setEditingEmployee(employee);
      reset({
        firstName: employee.firstName,
        lastName: employee.lastName,
        email: employee.email,
        phone: employee.phone,
        departmentId: employee.departmentId,
        jobTitle: employee.jobTitle,
        dateOfJoining: employee.dateOfJoining.split('T')[0],
        salary: employee.salary,
        address: employee.address,
      });
    } else {
      setEditingEmployee(null);
      reset({});
    }
    setShowModal(true);
  };

  const closeModal = () => {
    setShowModal(false);
    setEditingEmployee(null);
    reset({});
  };

  const onSubmit = async (data: CreateEmployeeDto) => {
    try {
      if (editingEmployee) {
        const updateData: UpdateEmployeeDto = { ...data, isActive: editingEmployee.isActive };
        const response = await employeesApi.update(editingEmployee.id, updateData);
        if (response.success) {
          showToast('Employee updated successfully', 'success');
          loadEmployees();
          closeModal();
        } else {
          showToast(response.error?.message || 'Failed to update employee', 'error');
        }
      } else {
        const response = await employeesApi.create(data);
        if (response.success) {
          showToast('Employee created successfully', 'success');
          loadEmployees();
          closeModal();
        } else {
          showToast(response.error?.message || 'Failed to create employee', 'error');
        }
      }
    } catch (error) {
      showToast('An error occurred', 'error');
    }
  };

  const handleDelete = async (id: number) => {
    if (!window.confirm('Are you sure you want to delete this employee?')) return;

    try {
      const response = await employeesApi.delete(id);
      if (response.success) {
        showToast('Employee deleted successfully', 'success');
        loadEmployees();
      } else {
        showToast(response.error?.message || 'Failed to delete employee', 'error');
      }
    } catch (error) {
      showToast('An error occurred', 'error');
    }
  };

  const handleExport = async (format: 'pdf' | 'excel') => {
    try {
      const blob = format === 'pdf'
        ? await employeesApi.exportPdf()
        : await employeesApi.exportExcel();

      const url = window.URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = `employees_${new Date().toISOString().split('T')[0]}.${format === 'pdf' ? 'pdf' : 'xlsx'}`;
      document.body.appendChild(a);
      a.click();
      window.URL.revokeObjectURL(url);
      document.body.removeChild(a);

      showToast(`Exported to ${format.toUpperCase()} successfully`, 'success');
    } catch (error) {
      showToast(`Failed to export to ${format.toUpperCase()}`, 'error');
    }
  };

  return (
    <div>
      <div className="d-flex justify-content-between align-items-center mb-4">
        <h2>Employees</h2>
        <div>
          <button className="btn btn-outline-primary me-2" onClick={() => handleExport('pdf')}>
            Export PDF
          </button>
          <button className="btn btn-outline-success me-2" onClick={() => handleExport('excel')}>
            Export Excel
          </button>
          <button className="btn btn-primary" onClick={() => openModal()}>
            Add Employee
          </button>
        </div>
      </div>

      <div className="card mb-4">
        <div className="card-body">
          <input
            type="text"
            className="form-control"
            placeholder="Search by name, email, or employee code..."
            value={search}
            onChange={(e) => setSearch(e.target.value)}
          />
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
                  <th>Code</th>
                  <th>Name</th>
                  <th>Email</th>
                  <th>Department</th>
                  <th>Job Title</th>
                  <th>Salary</th>
                  <th>Status</th>
                  <th>Actions</th>
                </tr>
              </thead>
              <tbody>
                {employees.map((employee) => (
                  <tr key={employee.id}>
                    <td>{employee.employeeCode}</td>
                    <td>{`${employee.firstName} ${employee.lastName}`}</td>
                    <td>{employee.email}</td>
                    <td>{employee.departmentName || 'N/A'}</td>
                    <td>{employee.jobTitle}</td>
                    <td>₹{employee.salary.toLocaleString()}</td>
                    <td>
                      <span className={`badge ${employee.isActive ? 'bg-success' : 'bg-danger'}`}>
                        {employee.isActive ? 'Active' : 'Inactive'}
                      </span>
                    </td>
                    <td>
                      <div className="btn-group btn-group-sm">
                        <button
                          className="btn btn-outline-primary"
                          onClick={() => openModal(employee)}
                        >
                          Edit
                        </button>
                        <button
                          className="btn btn-outline-danger"
                          onClick={() => handleDelete(employee.id)}
                        >
                          Delete
                        </button>
                      </div>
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

      {/* Modal */}
      {showModal && (
        <div className="modal show d-block" tabIndex={-1} style={{ backgroundColor: 'rgba(0,0,0,0.5)' }}>
          <div className="modal-dialog modal-lg">
            <div className="modal-content">
              <div className="modal-header">
                <h5 className="modal-title">
                  {editingEmployee ? 'Edit Employee' : 'Add Employee'}
                </h5>
                <button type="button" className="btn-close" onClick={closeModal}></button>
              </div>
              <form onSubmit={handleSubmit(onSubmit)}>
                <div className="modal-body">
                  <div className="row">
                    <div className="col-md-6 mb-3">
                      <label className="form-label">First Name *</label>
                      <input
                        type="text"
                        className={`form-control ${errors.firstName ? 'is-invalid' : ''}`}
                        {...register('firstName', { required: 'First name is required' })}
                      />
                      {errors.firstName && (
                        <div className="invalid-feedback">{errors.firstName.message}</div>
                      )}
                    </div>
                    <div className="col-md-6 mb-3">
                      <label className="form-label">Last Name *</label>
                      <input
                        type="text"
                        className={`form-control ${errors.lastName ? 'is-invalid' : ''}`}
                        {...register('lastName', { required: 'Last name is required' })}
                      />
                      {errors.lastName && (
                        <div className="invalid-feedback">{errors.lastName.message}</div>
                      )}
                    </div>
                  </div>
                  <div className="row">
                    <div className="col-md-6 mb-3">
                      <label className="form-label">Email *</label>
                      <input
                        type="email"
                        className={`form-control ${errors.email ? 'is-invalid' : ''}`}
                        {...register('email', {
                          required: 'Email is required',
                          pattern: {
                            value: /^[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,}$/i,
                            message: 'Invalid email address',
                          },
                        })}
                      />
                      {errors.email && (
                        <div className="invalid-feedback">{errors.email.message}</div>
                      )}
                    </div>
                    <div className="col-md-6 mb-3">
                      <label className="form-label">Phone *</label>
                      <input
                        type="text"
                        className={`form-control ${errors.phone ? 'is-invalid' : ''}`}
                        {...register('phone', { required: 'Phone is required' })}
                      />
                      {errors.phone && (
                        <div className="invalid-feedback">{errors.phone.message}</div>
                      )}
                    </div>
                  </div>
                  <div className="row">
                    <div className="col-md-6 mb-3">
                      <label className="form-label">Department</label>
                      <select className="form-select" {...register('departmentId')}>
                        <option value="">Select Department</option>
                        {departments.map((dept) => (
                          <option key={dept.id} value={dept.id}>
                            {dept.name}
                          </option>
                        ))}
                      </select>
                    </div>
                    <div className="col-md-6 mb-3">
                      <label className="form-label">Job Title *</label>
                      <input
                        type="text"
                        className={`form-control ${errors.jobTitle ? 'is-invalid' : ''}`}
                        {...register('jobTitle', { required: 'Job title is required' })}
                      />
                      {errors.jobTitle && (
                        <div className="invalid-feedback">{errors.jobTitle.message}</div>
                      )}
                    </div>
                  </div>
                  <div className="row">
                    <div className="col-md-6 mb-3">
                      <label className="form-label">Date of Joining *</label>
                      <input
                        type="date"
                        className={`form-control ${errors.dateOfJoining ? 'is-invalid' : ''}`}
                        {...register('dateOfJoining', { required: 'Date of joining is required' })}
                      />
                      {errors.dateOfJoining && (
                        <div className="invalid-feedback">{errors.dateOfJoining.message}</div>
                      )}
                    </div>
                    <div className="col-md-6 mb-3">
                      <label className="form-label">Salary *</label>
                      <input
                        type="number"
                        className={`form-control ${errors.salary ? 'is-invalid' : ''}`}
                        {...register('salary', {
                          required: 'Salary is required',
                          min: { value: 0, message: 'Salary must be positive' },
                        })}
                      />
                      {errors.salary && (
                        <div className="invalid-feedback">{errors.salary.message}</div>
                      )}
                    </div>
                  </div>
                  <div className="mb-3">
                    <label className="form-label">Address</label>
                    <textarea className="form-control" rows={3} {...register('address')}></textarea>
                  </div>
                </div>
                <div className="modal-footer">
                  <button type="button" className="btn btn-secondary" onClick={closeModal}>
                    Cancel
                  </button>
                  <button type="submit" className="btn btn-primary">
                    {editingEmployee ? 'Update' : 'Create'}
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

export default Employees;

