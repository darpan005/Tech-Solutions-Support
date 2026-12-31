import { useState } from "react";
import { Link, useNavigate, useLocation } from "react-router-dom";
import { Headset, Check, ArrowRight, MessageSquareText } from "lucide-react";
import api, { explain } from "../../services/api";
import { loginUser } from "../../services/authServices";
export default function Login({ register, login, notice }) {
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);
  const navigate = useNavigate();
  const location = useLocation();
  async function submit(e) {
    e.preventDefault();
    const data = Object.fromEntries(new FormData(e.currentTarget));
    if (register && data.password !== data.confirmPassword)
      return setError("Passwords must match.");
    setBusy(true);
    setError("");
    try {
      if (register) {
        await api.post("/Auth/register", data);
        navigate("/login", { state: { created: true } });
      } else if (login(await loginUser(data))) navigate("/");
      else setError("No supported role is assigned to this account.");
    } catch (err) {
      setError(explain(err));
    } finally {
      setBusy(false);
    }
  }
  return (
    <main className="auth">
      <section className="cover">
        <strong>
          <Headset /> TechSolutions
        </strong>
        <div className="art" aria-hidden="true">
          <div className="sheet">
            <MessageSquareText size={42} />
            <i />
            <i />
            <i />
          </div>
          <b>
            <Check size={48} />
          </b>
        </div>
        <div>
          <h1>Support in one place.</h1>
          <p>Track requests, share files and follow every reply.</p>
        </div>
      </section>
      <form onSubmit={submit} className="login">
        <small>SUPPORT PORTAL</small>
        <h1>{register ? "Create an account" : "Welcome back"}</h1>
        <p>
          {register
            ? "Register as a customer to request support."
            : "Sign in to your support workspace."}
        </p>
        {register && (
          <label>
            Full name
            <input
              name="fullName"
              required
              maxLength={50}
              autoComplete="name"
            />
          </label>
        )}
        <label>
          Email address
          <input
            type="email"
            name="email"
            required
            autoComplete="username"
            placeholder="you@example.com"
          />
        </label>
        <label>
          Password
          <input
            type="password"
            name="password"
            autoComplete={register ? "new-password" : "current-password"}
            required
            minLength={register ? 8 : 1}
          />
        </label>
        {register && (
          <>
            <p>
              Use at least 8 characters with uppercase, lowercase, a number and
              a symbol.
            </p>
            <label>
              Confirm password
              <input
                type="password"
                name="confirmPassword"
                required
                autoComplete="new-password"
              />
            </label>
          </>
        )}
        {(error || notice) && <p role="alert">{error || notice}</p>}
        {location.state?.created && !notice && (
          <p>Account created. Please sign in.</p>
        )}
        <button disabled={busy}>
          {busy ? "Please wait…" : register ? "Create account" : "Sign in"}{" "}
          <ArrowRight size={17} />
        </button>
        <p>
          {register ? "Already registered? " : "New customer? "}
          <Link to={register ? "/login" : "/register"}>
            {register ? "Sign in" : "Create an account"}
          </Link>
        </p>
      </form>
    </main>
  );
}
