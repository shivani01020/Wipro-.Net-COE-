import { useEffect, useState } from "react";
import api from "./api";
import "./Events.css";

function Events() {
  const [events, setEvents] = useState([]);
  const [message, setMessage] = useState("");
  const [editingEvent, setEditingEvent] = useState(null);

  const user = JSON.parse(localStorage.getItem("user"));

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

  const handleBooking = async (eventId) => {
    try {
      const token = localStorage.getItem("token");

      const response = await api.post(
        `/Booking/${eventId}`,
        {},
        {
          headers: {
            Authorization: `Bearer ${token}`,
          },
        }
      );

      setMessage(
        `Booking successful! Status: ${response.data.status}`
      );
    } catch (error) {
      setMessage(
        error.response?.data?.message || "Booking failed."
      );
    }
  };

  const handleEdit = async (event) => {
    try {
      const token = localStorage.getItem("token");

      const updatedEvent = {
        ...event,
        startDate: event.startDate,
        endDate: event.endDate,
      };

      await api.put(`/Event/${event.id}`, updatedEvent, {
        headers: {
          Authorization: `Bearer ${token}`,
        },
      });

      setMessage("Event updated successfully.");
      setEditingEvent(null);

      const response = await api.get("/Event");
      setEvents(response.data);
    } catch (error) {
      setMessage(
        error.response?.data?.message ||
          "Unable to update event."
      );
    }
  };

  const handleDelete = async (eventId) => {
    try {
      const token = localStorage.getItem("token");

      await api.delete(`/Event/${eventId}`, {
        headers: {
          Authorization: `Bearer ${token}`,
        },
      });

      setMessage("Event deleted successfully.");

      const response = await api.get("/Event");
      setEvents(response.data);
    } catch (error) {
      setMessage(
        error.response?.data?.message ||
          "Unable to delete event."
      );
    }
  };

  const handleCancel = async (eventId) => {
    try {
      const token = localStorage.getItem("token");

      const response = await api.put(
        `/Event/${eventId}/cancel`,
        {},
        {
          headers: {
            Authorization: `Bearer ${token}`,
          },
        }
      );

      setMessage(response.data.message);

      const updatedEvents = await api.get("/Event");
      setEvents(updatedEvents.data);
    } catch (error) {
      setMessage(
        error.response?.data?.message ||
          "Unable to cancel event."
      );
    }
  };

  const handlePublish = async (eventId) => {
    try {
      const token = localStorage.getItem("token");

      await api.put(
        `/Event/${eventId}/publish`,
        {},
        {
          headers: {
            Authorization: `Bearer ${token}`,
          },
        }
      );

      setMessage("Event published successfully.");

      const response = await api.get("/Event");
      setEvents(response.data);
    } catch (error) {
      setMessage(
        error.response?.data?.message ||
          "Unable to publish event."
      );
    }
  };

  return (
    <div className="events-container">

      {/* Edit Event */}
      {editingEvent && (
        <div className="edit-event-box">
          <h2>Edit Event</h2>

          <input
            value={editingEvent.title}
            onChange={(e) =>
              setEditingEvent({
                ...editingEvent,
                title: e.target.value,
              })
            }
            placeholder="Event title"
          />

          <textarea
            value={editingEvent.description}
            onChange={(e) =>
              setEditingEvent({
                ...editingEvent,
                description: e.target.value,
              })
            }
            placeholder="Description"
          />

          <input
            value={editingEvent.category}
            onChange={(e) =>
              setEditingEvent({
                ...editingEvent,
                category: e.target.value,
              })
            }
            placeholder="Category"
          />

          <input
            value={editingEvent.location}
            onChange={(e) =>
              setEditingEvent({
                ...editingEvent,
                location: e.target.value,
              })
            }
            placeholder="Location"
          />

          <input
            type="number"
            value={editingEvent.capacity}
            onChange={(e) =>
              setEditingEvent({
                ...editingEvent,
                capacity: Number(e.target.value),
              })
            }
            placeholder="Capacity"
          />

          <div className="edit-buttons">
            <button onClick={() => handleEdit(editingEvent)}>
              Save Changes
            </button>

            <button
              className="secondary-button"
              onClick={() => setEditingEvent(null)}
            >
              Cancel
            </button>
          </div>
        </div>
      )}

      {/* Events Heading */}
      <h2>Available Events</h2>

      {message && (
        <div className="events-message">
          {message}
        </div>
      )}

      {events.length === 0 && !message && (
        <p className="no-events">No events available.</p>
      )}

      {/* Event Cards */}
      <div className="events-grid">
        {events.map((event) => (
          <div className="event-card" key={event.id}>

            <div className="event-card-header">
              <h3>{event.title}</h3>

              <span
                className={`event-status ${
                  event.status?.toLowerCase()
                }`}
              >
                {event.status ||
                  (event.isPublished
                    ? "Published"
                    : "Unpublished")}
              </span>
            </div>

            <p className="event-description">
              {event.description}
            </p>

            <div className="event-details">
              <p>
                <strong>Category:</strong>{" "}
                {event.category}
              </p>

              <p>
                <strong>Location:</strong>{" "}
                {event.location}
              </p>

              <p>
                <strong>Start:</strong>{" "}
                {event.startDate}
              </p>

              <p>
                <strong>End:</strong>{" "}
                {event.endDate}
              </p>

              <p>
                <strong>Capacity:</strong>{" "}
                {event.capacity}
              </p>
            </div>

            {/* Participant */}
            {user?.role === "Participant" &&
              event.isPublished &&
              event.status !== "Cancelled" && (
                <button
                  onClick={() =>
                    handleBooking(event.id)
                  }
                >
                  Book Event
                </button>
              )}

            {/* Admin / Organiser */}
            {(user?.role === "Event Organiser" ||
              user?.role === "Super Admin") && (
              <div className="event-actions">

                <button
                  onClick={() =>
                    setEditingEvent(event)
                  }
                >
                  Edit Event
                </button>

                {event.status !== "Cancelled" && (
                  <button
                    onClick={() =>
                      handleCancel(event.id)
                    }
                  >
                    Cancel Event
                  </button>
                )}

                <button
                  onClick={() =>
                    handleDelete(event.id)
                  }
                >
                  Delete Event
                </button>

                {!event.isPublished && (
                  <button
                    onClick={() =>
                      handlePublish(event.id)
                    }
                  >
                    Publish Event
                  </button>
                )}

              </div>
            )}

          </div>
        ))}
      </div>
    </div>
  );
}

export default Events;
