import React, { useEffect, useState } from 'react';
import { useForm } from 'react-hook-form';
import { departmentsApi } from '../api/departments';
import { Department } from '../types';
import { Toast } from '../components/Toast';

const Departments = () => {
  const [departments, setDepartments] = useState<Department[]>([]);
  const [loading, setLoading] = useState(true);
  const [showModal, setShowModal] = useState(false);
  const [editingDepartment, setEditingDepartment] = useState<Department | null>(null);
  const [toast, setToast] = useState<{ message: string; type: 'success' | 'error' } | null>(null);

  const { register, handleSubmit, reset, formState: { errors } } = useForm<{ name: string }>();

  useEffect(() => {
    loadDepartments();
  }, []);

  const loadDepartments = async () => {
    setLoading(true);
    try {
      const response = await departmentsApi.getAll();
      if (response.success && response.data) {
        setDepartments(response.data);
      }
    } catch (error) {
      showToast('Failed to load departments', 'error');
    } finally {
      setLoading(false);
    }
  };

  const showToast = (message: string, type: 'success' | 'error') => {
    setToast({ message, type });
  };

  const openModal = (department?: Department) => {
    if (department) {
      setEditingDepartment(department);
      reset({ name: department.name });
    } else {
      setEditingDepartment(null);
      reset({});
    }
    setShowModal(true);
  };

  const closeModal = () => {
    setShowModal(false);
    setEditingDepartment(null);
    reset({});
  };

  const onSubmit = async (data: { name: string }) => {
    try {
      if (editingDepartment) {
        const response = await departmentsApi.update(editingDepartment.id, data);
        if (response.success) {
          showToast('Department updated successfully', 'success');
          loadDepartments();
          closeModal();
        } else {
          showToast(response.error?.message || 'Failed to update department', 'error');
        }
      } else {
        const response = await departmentsApi.create(data);
        if (response.success) {
          showToast('Department created successfully', 'success');
          loadDepartments();
          closeModal();
        } else {
          showToast(response.error?.message || 'Failed to create department', 'error');
        }
      }
    } catch (error) {
      showToast('An error occurred', 'error');
    }
  };

  const handleDelete = async (id: number) => {
    if (!window.confirm('Are you sure you want to delete this department?')) return;

    try {
      const response = await departmentsApi.delete(id);
      if (response.success) {
        showToast('Department deleted successfully', 'success');
        loadDepartments();
      } else {
        showToast(response.error?.message || 'Failed to delete department', 'error');
      }
    } catch (error) {
      showToast('An error occurred', 'error');
    }
  };

  return (
    <div>
      <div className="d-flex justify-content-between align-items-center mb-4">
        <h2>Departments</h2>
        <button className="btn btn-primary" onClick={() => openModal()}>
          Add Department
        </button>
      </div>

      {loading ? (
        <div className="text-center">
          <div className="spinner-border" role="status">
            <span className="visually-hidden">Loading...</span>
          </div>
        </div>
      ) : (
        <div className="table-responsive">
          <table className="table table-hover bg-white">
            <thead className="table-light">
              <tr>
                <th>ID</th>
                <th>Name</th>
                <th>Manager</th>
                <th>Created At</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              {departments.map((dept) => (
                <tr key={dept.id}>
                  <td>{dept.id}</td>
                  <td>{dept.name}</td>
                  <td>{dept.managerName || 'N/A'}</td>
                  <td>{new Date(dept.createdAt).toLocaleDateString()}</td>
                  <td>
                    <div className="btn-group btn-group-sm">
                      <button
                        className="btn btn-outline-primary"
                        onClick={() => openModal(dept)}
                      >
                        Edit
                      </button>
                      <button
                        className="btn btn-outline-danger"
                        onClick={() => handleDelete(dept.id)}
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
      )}

      {/* Modal */}
      {showModal && (
        <div className="modal show d-block" tabIndex={-1} style={{ backgroundColor: 'rgba(0,0,0,0.5)' }}>
          <div className="modal-dialog">
            <div className="modal-content">
              <div className="modal-header">
                <h5 className="modal-title">
                  {editingDepartment ? 'Edit Department' : 'Add Department'}
                </h5>
                <button type="button" className="btn-close" onClick={closeModal}></button>
              </div>
              <form onSubmit={handleSubmit(onSubmit)}>
                <div className="modal-body">
                  <div className="mb-3">
                    <label className="form-label">Department Name *</label>
                    <input
                      type="text"
                      className={`form-control ${errors.name ? 'is-invalid' : ''}`}
                      {...register('name', { required: 'Department name is required' })}
                    />
                    {errors.name && (
                      <div className="invalid-feedback">{errors.name.message}</div>
                    )}
                  </div>
                </div>
                <div className="modal-footer">
                  <button type="button" className="btn btn-secondary" onClick={closeModal}>
                    Cancel
                  </button>
                  <button type="submit" className="btn btn-primary">
                    {editingDepartment ? 'Update' : 'Create'}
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

export default Departments;

