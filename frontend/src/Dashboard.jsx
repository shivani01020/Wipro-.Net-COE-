
import { useEffect, useState } from "react";
import api from "./api";
import Events from "./Events";
import MyBookings from "./MyBookings";
import CreateEvent from "./CreateEvent";
import ManageBookings from "./ManageBookings";
import Notifications from "./Notifications";
import UserManagement from "./UserManagement";
import "./Dashboard.css";

function Dashboard() {
  const user = JSON.parse(localStorage.getItem("user"));
  const token = localStorage.getItem("token");

  const [summary, setSummary] = useState(null);
  const [message, setMessage] = useState("");
  const [reports, setReports] = useState([]);

  useEffect(() => {
    const loadDashboard = async () => {
      try {
        const response = await api.get("/Dashboard/summary", {
          headers: {
            Authorization: `Bearer ${token}`,
          },
        });

        setSummary(response.data);

        const reportsResponse = await api.get(
          "/Dashboard/event-reports",
          {
            headers: {
              Authorization: `Bearer ${token}`,
            },
          }
        );

        setReports(reportsResponse.data);
      } catch (error) {
        setMessage("Unable to load dashboard data.");
      }
    };

    if (user?.role === "Super Admin") {
      loadDashboard();
    }
  }, [token, user?.role]);

  const logout = () => {
    localStorage.removeItem("token");
    localStorage.removeItem("user");
    window.location.reload();
  };

  return (
    <div className="dashboard">

      {/* Header */}
      <div className="dashboard-header">
        <h1>Event Management System</h1>

        <h2>Welcome, {user?.fullName}</h2>

        <p>
          <strong>Email:</strong> {user?.email}
        </p>

        <p>
          <strong>Role:</strong> {user?.role}
        </p>
      </div>

      {/* Dashboard Summary */}
      {user?.role === "Super Admin" && summary && (
        <div className="dashboard-section">
          <h2>Dashboard Summary</h2>

          <div className="summary-grid">

            <div className="summary-card">
              <h3>Total Users</h3>
              <p>{summary.totalUsers}</p>
            </div>

            <div className="summary-card">
              <h3>Total Events</h3>
              <p>{summary.totalEvents}</p>
            </div>

            <div className="summary-card">
              <h3>Published Events</h3>
              <p>{summary.publishedEvents}</p>
            </div>

            <div className="summary-card">
              <h3>Total Bookings</h3>
              <p>{summary.totalBookings}</p>
            </div>

            <div className="summary-card">
              <h3>Confirmed Bookings</h3>
              <p>{summary.confirmedBookings}</p>
            </div>

            <div className="summary-card">
              <h3>Waitlisted Bookings</h3>
              <p>{summary.waitlistedBookings}</p>
            </div>

          </div>
        </div>
      )}

      {/* User Management */}
      {user?.role === "Super Admin" && (
        <div className="dashboard-section">
          <UserManagement />
        </div>
      )}

      {/* Event Reports */}
      {user?.role === "Super Admin" && reports.length > 0 && (
        <div className="dashboard-section">
          <h2>Event Attendance Reports</h2>

          <div className="reports-grid">
            {reports.map((report) => (
              <div className="report-card" key={report.eventId}>
                <h3>{report.eventTitle}</h3>

                <p>
                  <strong>Capacity:</strong> {report.capacity}
                </p>

                <p>
                  <strong>Confirmed:</strong>{" "}
                  {report.confirmedBookings}
                </p>

                <p>
                  <strong>Waitlisted:</strong>{" "}
                  {report.waitlistedBookings}
                </p>

                <p>
                  <strong>Cancelled:</strong>{" "}
                  {report.cancelledBookings}
                </p>

                <p>
                  <strong>Attended:</strong>{" "}
                  {report.attendedBookings}
                </p>

                <p>
                  <strong>Available Seats:</strong>{" "}
                  {report.availableSeats}
                </p>
              </div>
            ))}
          </div>
        </div>
      )}

      {/* Messages */}
      {message && (
        <div className="dashboard-message">
          {message}
        </div>
      )}

      {/* Create Event */}
      {(user?.role === "Super Admin" ||
        user?.role === "Event Organiser") && (
        <div className="dashboard-section">
          <CreateEvent />
        </div>
      )}

      {/* Manage Bookings */}
      {(user?.role === "Super Admin" ||
        user?.role === "Event Organiser") && (
        <div className="dashboard-section">
          <ManageBookings />
        </div>
      )}

      {/* Notifications */}
      <div className="dashboard-section">
        <Notifications />
      </div>

      {/* Events */}
      <div className="dashboard-section">
        <Events />
      </div>

      {/* My Bookings */}
      {user?.role === "Participant" && (
        <div className="dashboard-section">
          <MyBookings />
        </div>
      )}

      {/* Logout */}
      <div className="logout-section">
        <button className="logout-button" onClick={logout}>
          Logout
        </button>
      </div>

    </div>
  );
}

export default Dashboard;
