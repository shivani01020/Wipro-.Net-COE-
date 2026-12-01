import { useState } from "react";
import Login from "./Login";
import Dashboard from "./Dashboard";

function App() {
  const [loggedIn, setLoggedIn] = useState(
    !!localStorage.getItem("token")
  );

  const handleLogin = () => {
    setLoggedIn(true);
  };

  if (loggedIn) {
    return <Dashboard />;
  }

  return <Login onLogin={handleLogin} />;
}

export default App;