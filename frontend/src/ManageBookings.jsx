import { useEffect, useState } from "react";
import api from "./api";
import "./ManageBookings.css";

function ManageBookings() {
  const [events, setEvents] = useState([]);
  const [selectedEventId, setSelectedEventId] = useState("");
  const [bookings, setBookings] = useState([]);
  const [message, setMessage] = useState("");

  const user = JSON.parse(localStorage.getItem("user"));
  const token = localStorage.getItem("token");

  useEffect(() => {
    const loadEvents = async () => {
      try {
        const response = await api.get("/Event");
        setEvents(response.data);
      } catch (error) {
        setMessage("Unable to load events.");
      }
    };

    loadEvents();
  }, []);

  const loadBookings = async (eventId) => {
    if (!eventId) {
      setBookings([]);
      return;
    }

    try {
      const response = await api.get(
        `/Booking/event/${eventId}`,
        {
          headers: {
            Authorization: `Bearer ${token}`,
          },
        }
      );

      setBookings(response.data);
      setMessage("");
    } catch (error) {
      setMessage(
        error.response?.data?.message ||
          "Unable to load event bookings."
      );
    }
  };

  const handleAttendance = async (bookingId) => {
    try {
      const response = await api.put(
        `/Booking/${bookingId}/attendance`,
        {},
        {
          headers: {
            Authorization: `Bearer ${token}`,
          },
        }
      );

      setMessage(response.data.message);

      await loadBookings(selectedEventId);
    } catch (error) {
      setMessage(
        error.response?.data?.message ||
          "Unable to mark attendance."
      );
    }
  };

  if (
    user?.role !== "Super Admin" &&
    user?.role !== "Event Organiser"
  ) {
    return null;
  }

  return (
    <div className="manage-bookings-container">
      <h2>Manage Participant Bookings</h2>

      <div className="booking-selector">
        <label>Select Event</label>

        <select
          value={selectedEventId}
          onChange={(e) => {
            setSelectedEventId(e.target.value);
            loadBookings(e.target.value);
          }}
        >
          <option value="">Select an event</option>

          {events.map((event) => (
            <option key={event.id} value={event.id}>
              {event.title}
            </option>
          ))}
        </select>
      </div>

      {message && (
        <div className="booking-message">
          {message}
        </div>
      )}

      {selectedEventId &&
        bookings.length === 0 &&
        !message && (
          <p className="no-bookings">
            No bookings found for this event.
          </p>
        )}

      {bookings.length > 0 && (
        <div className="bookings-grid">
          {bookings.map((booking) => (
            <div
              className="booking-card"
              key={booking.id}
            >
              <div className="booking-card-header">
                <h3>
                  Booking #{booking.id}
                </h3>

                <span
                  className={`booking-status ${booking.status.toLowerCase()}`}
                >
                  {booking.status}
                </span>
              </div>

              <div className="booking-details">
                <p>
                  <strong>Participant:</strong>{" "}
                  {booking.userName}
                </p>

                <p>
                  <strong>Email:</strong>{" "}
                  {booking.userEmail}
                </p>

                <p>
                  <strong>Booking Date:</strong>{" "}
                  {booking.bookingDate}
                </p>

                <p>
                  <strong>Attendance:</strong>{" "}
                  {booking.isAttended
                    ? "Attended"
                    : "Not Attended"}
                </p>
              </div>

              {booking.status === "Confirmed" &&
                !booking.isAttended && (
                  <button
                    onClick={() =>
                      handleAttendance(booking.id)
                    }
                  >
                    Mark Attendance
                  </button>
                )}
            </div>
          ))}
        </div>
      )}
    </div>
  );
}

export default ManageBookings;