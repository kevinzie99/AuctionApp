import type { User, JWT, LoginUser } from "../types/Types";
import { setToken, setUserName, setUserId, baseUrl } from "../utils/config";

export const login = async (loginuser: LoginUser) => {
  const response = await fetch(baseUrl + "user/login", {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(loginuser),
  });

  if (response.ok) {
    const jwt: JWT = await response.json();
    setToken(jwt.token);
    setUserName(jwt.name);
    setUserId(jwt.id);
  }
  return response.ok;
};

export const register = async (user: User) => {
  const response = await fetch(baseUrl + "user/register", {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(user),
  });

  return response.ok;
};
