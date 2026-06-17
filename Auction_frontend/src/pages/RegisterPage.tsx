import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { register, login } from "../services/userService";
import type { User, LoginUser } from "../types/Types";
import "./RegisterPage.css";

function RegisterPage() {
  const [name, setName] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const navigate = useNavigate();
  const [error, setError] = useState("");

  const handleRegister = async () => {
    const user: User = { id: 0, name, email, password };
    const success = await register(user);
    if (success) {
      const loginUser: LoginUser = { email, password };
      await login(loginUser);
      navigate("/auctions");
    } else {
      setError("Email redan registrerad");
    }
  };

  return (
    <div className="register-page">
      <button onClick={() => navigate("/")} className="back-button">
        ←
      </button>
      <h1>Register</h1>
      <input
        type="text"
        value={name}
        onChange={(e) => setName(e.target.value)}
        placeholder="Name"
      />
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
        onClick={handleRegister}
        disabled={!name || !email || !password}
        className="submit-button"
      >
        Registrera
      </button>
    </div>
  );
}

export default RegisterPage;