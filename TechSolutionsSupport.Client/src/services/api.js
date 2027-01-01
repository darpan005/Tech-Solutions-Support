import axios from "axios";
const api = axios.create({
  baseURL: import.meta.env.DEV
    ? "/api"
    : import.meta.env.VITE_API_BASE_URL || "http://localhost:5122/api",
  timeout: 30000,
});
api.interceptors.request.use((config) => {
  const token = localStorage.getItem("token");
  if (token) config.headers.Authorization = "Bearer " + token;
  return config;
});
api.interceptors.response.use(
  (r) => r,
  (error) => {
    if (
      error.response?.status === 401 &&
      error.config.headers.Authorization ===
        "Bearer " + localStorage.getItem("token") &&
      localStorage.getItem("token")
    )
      window.dispatchEvent(new Event("expired"));
    return Promise.reject(error);
  },
);
export function explain(error) {
  const d = error.response?.data;
  if (!d)
    return error.response
      ? "Request failed (" + error.response.status + ")."
      : "Cannot reach the support service. Please try again.";
  if (typeof d === "string") return d.slice(0, 300);
  if (Array.isArray(d))
    return d.map((x) => x.description || x.message || String(x)).join(" ");
  return (
    (d.errors && Object.values(d.errors).flat().join(" ")) ||
    d.message ||
    d.title ||
    "Request failed. Please try again."
  );
}
export default api;
