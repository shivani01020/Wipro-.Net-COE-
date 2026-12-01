import { useEffect, useState } from "react";
import api from "./api";

function UserManagement() {
  const [users, setUsers] = useState([]);
  const [message, setMessage] = useState("");

  const token = localStorage.getItem("token");

  const loadUsers = async () => {
    try {
      const response = await api.get("/UserManagement", {
        headers: {
          Authorization: `Bearer ${token}`,
        },
      });

      setUsers(response.data);
    } catch (error) {
      setMessage(
        error.response?.data?.message || "Unable to load users."
      );
    }
  };

  useEffect(() => {
    loadUsers();
  }, []);

  const updateRole = async (userId, roleId) => {
    try {
      const response = await api.put(
        `/UserManagement/${userId}/role/${roleId}`,
        {},
        {
          headers: {
            Authorization: `Bearer ${token}`,
          },
        }
      );

      setMessage(response.data.message);
      await loadUsers();
    } catch (error) {
      setMessage(
        error.response?.data?.message || "Unable to update role."
      );
    }
  };

  return (
    <div>
      <h2>User Management</h2>

      {message && <p>{message}</p>}

      {users.map((user) => (
        <div key={user.id}>
          <p>
            <strong>{user.fullName}</strong>
          </p>

          <p>Email: {user.email}</p>
          <p>Current Role: {user.role}</p>

          <select
            value={
              user.role === "Super Admin"
                ? 1
                : user.role === "Event Organiser"
                ? 2
                : 3
            }
            onChange={(e) =>
              updateRole(user.id, e.target.value)
            }
          >
            <option value="1">Super Admin</option>
            <option value="2">Event Organiser</option>
            <option value="3">Participant</option>
          </select>
        </div>
      ))}
    </div>
  );
}

export default UserManagement;