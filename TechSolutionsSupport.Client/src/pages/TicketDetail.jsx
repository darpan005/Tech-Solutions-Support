import { useEffect, useState } from "react";
import api, { explain } from "../services/api";
import { Action, TicketForm, statuses, date } from "./Controls";

function Feed({ url, children, empty }) {
  const [items, set] = useState(null);
  const [error, fail] = useState("");
  useEffect(() => {
    const controller = new AbortController();
    api
      .get(url, { signal: controller.signal })
      .then((res) => set(res.data))
      .catch((e) => {
        if (!controller.signal.aborted) fail(explain(e));
      });
    return () => controller.abort();
  }, [url]);
  if (error) return <p role="alert">{error}</p>;
  return !items ? (
    <p>Loading…</p>
  ) : items.length ? (
    items.map(children)
  ) : (
    <p>{empty}</p>
  );
}

function Download({ file }) {
  const [error, set] = useState("");
  async function download() {
    try {
      const res = await api.get("/attachments/" + file.id + "/download", {
        responseType: "blob",
      });
      const link = document.createElement("a");
      link.href = URL.createObjectURL(res.data);
      link.download = file.fileName;
      link.click();
      setTimeout(() => URL.revokeObjectURL(link.href), 60000);
    } catch {
      set("Download failed. Please try again.");
    }
  }
  return (
    <div>
      <button className="light" onClick={download}>
        {file.fileName} · {Math.ceil(file.fileSize / 1024)} KB
      </button>
      {error && <p role="alert">{error}</p>}
    </div>
  );
}

export default function TicketDetail({
  ticket: t,
  user,
  agents,
  customers,
  back,
  refresh,
}) {
  const base = "/Tickets/" + t.id;
  const agent = "/agent/tickets/" + t.id;
  const admin = user.role === "Admin",
    customer = user.role === "Customer",
    closed = t.status === "Closed",
    resolved = t.status === "Resolved";
  return (
    <>
      <button className="light" onClick={back}>
        ← All tickets
      </button>
      <div className="grid">
        <div>
          <section>
            <small>
              #{t.id.slice(0, 8)} · {t.priority} · {t.status}
            </small>
            <h2>{t.title}</h2>
            <em>{date(t.createdAt)}</em>
            <p>{t.description}</p>
            {t.resolutionMessage && (
              <>
                <h3>Resolution</h3>
                <p>{t.resolutionMessage}</p>
              </>
            )}
            {customer && t.status === "Open" && (
              <details>
                <summary>Edit ticket</summary>
                <TicketForm ticket={t} refresh={refresh} />
                <Action
                  method="delete"
                  url={base}
                  label="Delete ticket"
                  confirmText="Delete this ticket?"
                  back
                  refresh={refresh}
                />
              </details>
            )}
          </section>
          {!admin && (
            <section>
              <h2>Conversation</h2>
              <Feed url={base + "/messages"} empty="No messages yet.">
                {(m) => (
                  <article key={m.id}>
                    <b>
                      {m.senderId === user.userId
                        ? "You"
                        : customer
                          ? "Support"
                          : "Customer"}
                    </b>
                    <em>{date(m.createdAt)}</em>
                    <p>{m.message}</p>
                  </article>
                )}
              </Feed>
              {!closed && (
                <Action
                  url={base + "/messages"}
                  refresh={refresh}
                  label="Send reply"
                >
                  <textarea
                    aria-label="Reply"
                    placeholder="Write a reply…"
                    name="message"
                    required
                  />
                </Action>
              )}
            </section>
          )}
        </div>
        <div>
          {admin && (
            <section>
              <h2>Assignment</h2>
              <p>
                Customer ·{" "}
                {customers.find((c) => c.id === t.customerId)?.fullName ||
                  t.customerId}
              </p>
              <p>
                Agent ·{" "}
                {agents.find((a) => a.id === t.assignedAgentId)?.fullName ||
                  "Unassigned"}
              </p>
              <Action
                url={"/admin/tickets/" + t.id + "/assign"}
                method="put"
                refresh={refresh}
                label="Assign ticket"
              >
                <select name="agentId" required aria-label="Agent">
                  <option value="">Select active agent</option>
                  {agents
                    .filter((a) => a.isActive)
                    .map((a) => (
                      <option value={a.id} key={a.id}>
                        {a.fullName} ({a.email})
                      </option>
                    ))}
                </select>
              </Action>
            </section>
          )}
          {customer && resolved && (
            <section>
              <h2>Review resolution</h2>
              <Action
                method="patch"
                url={base + "/close"}
                refresh={refresh}
                label="Close ticket"
              >
                <label>
                  Feedback (optional)
                  <textarea name="feedback" />
                </label>
              </Action>
              <Action
                method="patch"
                url={base + "/reopen"}
                refresh={refresh}
                label="Reopen ticket"
              >
                <label>
                  Reason for reopening
                  <textarea name="reason" required />
                </label>
              </Action>
            </section>
          )}
          {user.role === "Agent" && (
            <section>
              <h2>Agent actions</h2>
              {!closed && (
                <>
                  <Action
                    url={agent + "/status"}
                    method="patch"
                    label="Update status"
                    refresh={refresh}
                  >
                    <select name="status" aria-label="New status" required>
                      <option value="">Choose status</option>
                      {statuses
                        .filter((s) => s !== t.status && s !== "Resolved")
                        .map((s) => (
                          <option key={s}>{s}</option>
                        ))}
                    </select>
                  </Action>
                  {!resolved && (
                    <Action
                      url={agent + "/resolve"}
                      method="patch"
                      label="Resolve ticket"
                      refresh={refresh}
                    >
                      <label>
                        Resolution
                        <textarea required name="resolutionMessage" />
                      </label>
                    </Action>
                  )}
                </>
              )}
              <Action
                url={agent + "/notes"}
                label="Add internal note"
                refresh={refresh}
              >
                <label>
                  Internal note
                  <textarea required name="note" />
                </label>
              </Action>
            </section>
          )}
          {!admin && (
            <section>
              <h2>Attachments</h2>
              <Feed url={base + "/attachments"} empty="No files attached.">
                {(f) => <Download file={f} key={f.id} />}
              </Feed>
              {!closed && (
                <Action
                  upload
                  url={base + "/attachments"}
                  refresh={refresh}
                  label="Upload"
                >
                  <label>
                    PDF, JPG or PNG up to 5 MB
                    <input
                      name="file"
                      type="file"
                      accept=".pdf,.jpg,.jpeg,.png"
                      required
                    />
                  </label>
                </Action>
              )}
            </section>
          )}
          <section>
            <h2>History</h2>
            <Feed url={base + "/history"} empty="No activity yet.">
              {(h) => (
                <article key={h.id}>
                  {h.action}
                  <em>{date(h.createdAt)}</em>
                  {[h.oldValue, h.newValue].filter(Boolean).join(" → ")}
                </article>
              )}
            </Feed>
          </section>
        </div>
      </div>
    </>
  );
}
