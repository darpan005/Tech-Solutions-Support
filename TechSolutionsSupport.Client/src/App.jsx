import { BrowserRouter, Routes, Route, Navigate } from "react-router-dom";
import AuthProvider from "./context/AuthContext";
import Login from "./pages/auth/Login";
import Register from "./pages/auth/Register";
import Home from "./pages/Home";
import "./App.css";
export default function App() {
  return (
    <BrowserRouter>
      <AuthProvider>
        {(session) =>
          session.user ? (
            <Home user={session.user} logout={session.logout} />
          ) : (
            <Routes>
              <Route path="/register" element={<Register />} />
              <Route path="*" element={<Navigate to="/login" replace />} />
              <Route path="/login" element={<Login {...session} />} />
            </Routes>
          )
        }
      </AuthProvider>
    </BrowserRouter>
  );
}
