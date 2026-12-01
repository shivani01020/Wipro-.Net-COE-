import { useEffect, useState } from "react";
import api from "./api";
import "./MyBookings.css";

function MyBookings() {
  const [bookings, setBookings] = useState([]);
  const [message, setMessage] = useState("");

  useEffect(() => {
    const loadBookings = async () => {
      try {
        const token = localStorage.getItem("token");

        const response = await api.get("/Booking/my-bookings", {
          headers: {
            Authorization: `Bearer ${token}`,
          },
        });

        setBookings(response.data);
      } catch (error) {
        setMessage("Unable to load bookings.");
      }
    };

    loadBookings();
  }, []);

  const handleCancel = async (bookingId) => {
    try {
      const token = localStorage.getItem("token");

      const response = await api.put(
        `/Booking/${bookingId}/cancel`,
        {},
        {
          headers: {
            Authorization: `Bearer ${token}`,
          },
        }
      );

      setMessage(response.data.message);

      setBookings((currentBookings) =>
        currentBookings.map((booking) =>
          booking.id === bookingId
            ? { ...booking, status: "Cancelled" }
            : booking
        )
      );
    } catch (error) {
      setMessage(
        error.response?.data?.message ||
          "Unable to cancel booking."
      );
    }
  };

  return (
    <div className="my-bookings-container">
      <h2>My Bookings</h2>

      {message && (
        <div className="my-bookings-message">
          {message}
        </div>
      )}

      {bookings.length === 0 && !message && (
        <p className="no-bookings">
          You have no bookings.
        </p>
      )}

      <div className="my-bookings-grid">
        {bookings.map((booking) => (
          <div
            className="my-booking-card"
            key={booking.id}
          >
            <div className="my-booking-header">
              <h3>{booking.eventTitle}</h3>

              <span
                className={`my-booking-status ${booking.status.toLowerCase()}`}
              >
                {booking.status}
              </span>
            </div>

            <div className="my-booking-details">
              <p>
                <strong>Booking ID:</strong>{" "}
                {booking.id}
              </p>

              <p>
                <strong>Booking Date:</strong>{" "}
                {booking.bookingDate}
              </p>
            </div>

            {booking.status === "Confirmed" && (
              <button
                onClick={() =>
                  handleCancel(booking.id)
                }
              >
                Cancel Booking
              </button>
            )}
          </div>
        ))}
      </div>
    </div>
  );
}

export default MyBookings;