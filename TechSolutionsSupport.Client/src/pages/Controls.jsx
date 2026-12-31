import { useState } from "react";
import api, { explain } from "../services/api";
// eslint-disable-next-line react-refresh/only-export-components
export const priorities = ["Low", "Medium", "High", "Critical"];
// eslint-disable-next-line react-refresh/only-export-components
export const statuses = [
  "Open",
  "In Progress",
  "Waiting For Customer",
  "Resolved",
  "Closed",
];
// eslint-disable-next-line react-refresh/only-export-components
export const date = (value) => new Date(value).toLocaleString();
export function Action({
  children,
  url,
  method = "post",
  label,
  refresh,
  body,
  back = false,
  confirmText,
  upload = false,
}) {
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  async function submit(event) {
    event.preventDefault();
    if (confirmText && !window.confirm(confirmText)) return;
    const form = new FormData(event.currentTarget);
    if (upload && (!form.get("file").size || form.get("file").size > 5242880))
      return setError("Choose a nonempty file up to 5 MB.");
    setBusy(true);
    setError("");
    try {
      await api({
        url,
        method,
        data: body ?? (upload ? form : Object.fromEntries(form)),
      });
      refresh(
        method === "delete"
          ? "Ticket deleted."
          : upload
            ? "File uploaded."
            : "Changes saved.",
        back,
      );
    } catch (e) {
      setError(explain(e));
      setBusy(false);
    }
  }
  return (
    <form onSubmit={submit}>
      {children}
      {error && <p role="alert">{error}</p>}
      <button disabled={busy} className={confirmText ? "light" : ""}>
        {busy ? "Saving…" : label}
      </button>
    </form>
  );
}
export function TicketForm({ ticket, refresh }) {
  return (
    <Action
      url={"/Tickets" + (ticket ? "/" + ticket.id : "")}
      method={ticket ? "put" : "post"}
      label={ticket ? "Save changes" : "Create ticket"}
      refresh={refresh}
      back={!ticket}
    >
      <label>
        Title
        <input
          name="title"
          defaultValue={ticket?.title}
          required
          minLength={5}
          maxLength={100}
        />
      </label>
      <label>
        Priority
        <select name="priority" defaultValue={ticket?.priority || "Medium"}>
          {priorities.map((p) => (
            <option key={p}>{p}</option>
          ))}
        </select>
      </label>
      <label>
        Description
        <textarea
          name="description"
          defaultValue={ticket?.description}
          required
          minLength={10}
          maxLength={2000}
        />
      </label>
    </Action>
  );
}
