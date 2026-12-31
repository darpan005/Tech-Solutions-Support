import { useState, useEffect } from "react";
import { getUserProfile } from "../services/authServices";
function clear() {
  localStorage.removeItem("token");
  localStorage.removeItem("supportUser");
}
export default function AuthProvider({ children }) {
  const [user, setUser] = useState(null);
  const [checking, setChecking] = useState(true);
  const [notice, setNotice] = useState("");
  function logout(message = "") {
    clear();
    setUser(null);
    setNotice(message);
  }
  function login({ token, roles, fullName, email, userId }) {
    const role = ["Admin", "Agent", "Customer"].find((r) => roles?.includes(r));
    if (!role || !token) return false;
    const profile = { role, fullName, email, userId };
    localStorage.setItem("supportUser", JSON.stringify(profile));
    localStorage.setItem("token", token);
    setUser(profile);
    setNotice("");
    return true;
  }
  useEffect(() => {
    let live = true;
    function expire() {
      logout("Your session expired. Sign in again.");
    }
    function sync(e) {
      if (e.key === "token" || !e.key) location.reload();
    }
    window.addEventListener("expired", expire);
    window.addEventListener("storage", sync);
    async function restore() {
      try {
        const saved = JSON.parse(localStorage.getItem("supportUser"));
        if (!saved || !localStorage.getItem("token")) return;
        const profile = await getUserProfile();
        if (live && profile.userId === saved.userId) setUser(saved);
        else if (live) clear();
      } catch {
        if (live && !localStorage.getItem("token")) expire();
        else if (live) setNotice("Session verification failed. Sign in again.");
      } finally {
        if (live) setChecking(false);
      }
    }
    restore();
    return () => {
      live = false;
      window.removeEventListener("expired", expire);
      window.removeEventListener("storage", sync);
    };
  }, []);
  return checking ? (
    <p>Checking session…</p>
  ) : (
    children({ user, login, logout, notice })
  );
}
