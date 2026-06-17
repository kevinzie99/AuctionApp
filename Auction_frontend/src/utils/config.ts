export const baseUrl = "https://localhost:7091/api/";

export const setToken = (token: string) => {
  localStorage.setItem("accessToken", token);
};

export const getToken = () => {
  const token: string = String(localStorage.getItem("accessToken"));
  return token;
};

export const setUserName = (name: string) => {
  localStorage.setItem("userName", name);
};

export const getUserName = () => {
  return localStorage.getItem("userName") || "";
};

export const setUserId = (id: number) => {
  localStorage.setItem("userId", id.toString());
};

export const getUserId = () => {
  return Number(localStorage.getItem("userId"));
};

export const logout = () => {
  localStorage.removeItem("accessToken");
  localStorage.removeItem("userName");
  localStorage.removeItem("userId");
};