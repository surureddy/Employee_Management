import { Outlet, Link, useNavigate, useLocation } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

const Layout = () => {
  const { user, logout } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  const isActive = (path: string) => location.pathname === path;

  return (
    <div className="container-fluid">
      <div className="row">
        {/* Sidebar */}
        <div className="col-md-2 sidebar p-0">
          <div className="p-3">
            <h4 className="text-white mb-4">EMS</h4>
            <nav className="nav flex-column">
              <Link
                to="/dashboard"
                className={`nav-link ${isActive('/dashboard') ? 'active' : ''}`}
              >
                <i className="bi bi-speedometer2 me-2"></i>
                Dashboard
              </Link>
              <Link
                to="/employees"
                className={`nav-link ${isActive('/employees') ? 'active' : ''}`}
              >
                <i className="bi bi-people me-2"></i>
                Employees
              </Link>
              <Link
                to="/departments"
                className={`nav-link ${isActive('/departments') ? 'active' : ''}`}
              >
                <i className="bi bi-building me-2"></i>
                Departments
              </Link>
              <Link
                to="/attendance"
                className={`nav-link ${isActive('/attendance') ? 'active' : ''}`}
              >
                <i className="bi bi-clock me-2"></i>
                Attendance
              </Link>
              <Link
                to="/reports"
                className={`nav-link ${isActive('/reports') ? 'active' : ''}`}
              >
                <i className="bi bi-file-earmark-bar-graph me-2"></i>
                Reports
              </Link>
            </nav>
          </div>
        </div>

        {/* Main Content */}
        <div className="col-md-10 main-content">
          {/* Top Navbar */}
          <nav className="navbar navbar-light bg-white border-bottom px-4">
            <span className="navbar-brand mb-0 h1">Employee Management System</span>
            <div className="d-flex align-items-center">
              <span className="me-3">
                {user?.fullName} <span className="badge bg-primary">{user?.role}</span>
              </span>
              <button className="btn btn-outline-danger btn-sm" onClick={handleLogout}>
                Logout
              </button>
            </div>
          </nav>

          {/* Page Content */}
          <div className="p-4">
            <Outlet />
          </div>
        </div>
      </div>
    </div>
  );
};

export default Layout;

