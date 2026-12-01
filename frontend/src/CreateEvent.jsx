import { useState } from "react";
import api from "./api";
import "./CreateEvent.css";

function CreateEvent() {
  const [form, setForm] = useState({
    title: "",
    description: "",
    category: "",
    location: "",
    startDate: "",
    endDate: "",
    capacity: "",
    isPublished: false,
  });

  const [message, setMessage] = useState("");

  const handleChange = (e) => {
    const { name, value, type, checked } = e.target;

    setForm({
      ...form,
      [name]: type === "checkbox" ? checked : value,
    });
  };

  const handleSubmit = async (e) => {
    e.preventDefault();

    try {
      const token = localStorage.getItem("token");

      const response = await api.post(
        "/Event",
        {
          ...form,
          capacity: Number(form.capacity),
        },
        {
          headers: {
            Authorization: `Bearer ${token}`,
          },
        }
      );

      setMessage(
        `Event created successfully! ID: ${response.data.id}`
      );

      setForm({
        title: "",
        description: "",
        category: "",
        location: "",
        startDate: "",
        endDate: "",
        capacity: "",
        isPublished: false,
      });
    } catch (error) {
      setMessage(
        error.response?.data?.message ||
          "Unable to create event."
      );
    }
  };

  return (
    <div className="create-event-container">
      <h2>Create Event</h2>

      <form
        className="create-event-form"
        onSubmit={handleSubmit}
      >
        <div className="form-group">
          <label>Event Title</label>
          <input
            name="title"
            placeholder="Enter event title"
            value={form.title}
            onChange={handleChange}
            required
          />
        </div>

        <div className="form-group">
          <label>Description</label>
          <textarea
            name="description"
            placeholder="Enter event description"
            value={form.description}
            onChange={handleChange}
            required
          />
        </div>

        <div className="form-row">
          <div className="form-group">
            <label>Category</label>
            <input
              name="category"
              placeholder="e.g. Workshop"
              value={form.category}
              onChange={handleChange}
              required
            />
          </div>

          <div className="form-group">
            <label>Location</label>
            <input
              name="location"
              placeholder="e.g. Bhopal"
              value={form.location}
              onChange={handleChange}
              required
            />
          </div>
        </div>

        <div className="form-row">
          <div className="form-group">
            <label>Start Date & Time</label>
            <input
              type="datetime-local"
              name="startDate"
              value={form.startDate}
              onChange={handleChange}
              required
            />
          </div>

          <div className="form-group">
            <label>End Date & Time</label>
            <input
              type="datetime-local"
              name="endDate"
              value={form.endDate}
              onChange={handleChange}
              required
            />
          </div>
        </div>

        <div className="form-group capacity-group">
          <label>Capacity</label>
          <input
            type="number"
            name="capacity"
            placeholder="Enter maximum participants"
            value={form.capacity}
            onChange={handleChange}
            min="1"
            required
          />
        </div>

        <label className="publish-option">
          <input
            type="checkbox"
            name="isPublished"
            checked={form.isPublished}
            onChange={handleChange}
          />
          <span>Publish immediately</span>
        </label>

        <button
          className="create-event-button"
          type="submit"
        >
          Create Event
        </button>
      </form>

      {message && (
        <div className="create-event-message">
          {message}
        </div>
      )}
    </div>
  );
}

export default CreateEvent;
