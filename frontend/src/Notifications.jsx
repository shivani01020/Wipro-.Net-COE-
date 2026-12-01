import { useEffect, useState } from "react";
import api from "./api";
import "./Notifications.css";

function Notifications() {
  const [notifications, setNotifications] = useState([]);
  const [message, setMessage] = useState("");

  useEffect(() => {
    const loadNotifications = async () => {
      try {
        const token = localStorage.getItem("token");

        const response = await api.get("/Notification", {
          headers: {
            Authorization: `Bearer ${token}`,
          },
        });

        setNotifications(response.data);
      } catch (error) {
        setMessage("Unable to load notifications.");
      }
    };

    loadNotifications();
  }, []);

  const markAsRead = async (notificationId) => {
    try {
      const token = localStorage.getItem("token");

      await api.put(
        `/Notification/${notificationId}/read`,
        {},
        {
          headers: {
            Authorization: `Bearer ${token}`,
          },
        }
      );

      setNotifications((current) =>
        current.map((notification) =>
          notification.id === notificationId
            ? { ...notification, isRead: true }
            : notification
        )
      );
    } catch (error) {
      setMessage("Unable to mark notification as read.");
    }
  };

  return (
    <div className="notifications-container">
      <h2>Notifications</h2>

      {message && (
        <div className="notification-message">
          {message}
        </div>
      )}

      {notifications.length === 0 && !message && (
        <p className="no-notifications">
          No notifications yet.
        </p>
      )}

      <div className="notifications-list">
        {notifications.map((notification) => (
          <div
            className={`notification-card ${
              notification.isRead ? "read" : "unread"
            }`}
            key={notification.id}
          >
            <div className="notification-header">
              <h3>{notification.type}</h3>

              <span className="notification-status">
                {notification.isRead
                  ? "Read"
                  : "Unread"}
              </span>
            </div>

            <p className="notification-message-text">
              {notification.message}
            </p>

            {!notification.isRead && (
              <button
                onClick={() =>
                  markAsRead(notification.id)
                }
              >
                Mark as Read
              </button>
            )}
          </div>
        ))}
      </div>
    </div>
  );
}

export default Notifications;