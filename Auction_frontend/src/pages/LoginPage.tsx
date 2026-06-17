import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { login } from "../services/userService";
import type { LoginUser } from "../types/Types";
import "./LoginPage.css";

function LoginPage() {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");
  const navigate = useNavigate();

  const handleLogin = async () => {
    const user: LoginUser = { email, password };
    const success = await login(user);
    if (success) {
      navigate("/auctions");
    } else {
      setError("Fel email eller lösenord");
    }
  };

  return (
    <div className="login-page">
      <h1>Login</h1>
      <input
        type="email"
        value={email}
        onChange={(e) => setEmail(e.target.value)}
        placeholder="Email"
      />
      <input
        type="password"
        value={password}
        onChange={(e) => setPassword(e.target.value)}
        placeholder="Lösenord"
      />
      {error && <p className="error-text">{error}</p>}
      <button
        onClick={handleLogin}
        disabled={!email || !password}
        className="login-button"
      >
        Logga in
      </button>
      <button
        onClick={() => navigate("/register")}
        className="register-link-button"
      >
        Registrera
      </button>
    </div>
  );
}

export default LoginPage;
