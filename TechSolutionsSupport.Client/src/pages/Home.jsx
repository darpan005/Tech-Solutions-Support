import {
  CircleDot,
  Clock3,
  CircleCheckBig,
  Archive,
  Inbox,
  Timer,
  UserRound,
} from "lucide-react";
import { useState, useEffect } from "react";
import {
  Headset,
  LogOut,
  RefreshCw,
  Plus,
  Ticket,
  Users,
  ChartColumn,
} from "lucide-react";
import api, { explain } from "../services/api";
import TicketDetail from "./TicketDetail";
import { TicketForm, Action, priorities, statuses, date } from "./Controls";

async function load(path, signal) {
  const { data } = await api.get(path, { signal, params: { pageSize: 100 } });
  if (!data.totalPages || data.totalPages === 1) return data.data ?? data;
  const rows = [...data.data];
  for (let page = 2; page <= data.totalPages; page++) {
    const result = await api.get(path, {
      signal,
      params: { pageSize: 100, page },
    });
    rows.push(...result.data.data);
  }
  return rows;
}
export default function Home({ user, logout }) {
  const admin = user.role === "Admin",
    customer = user.role === "Customer";
  const [tab, setTab] = useState("Tickets");
  const [revision, setRevision] = useState(0);
  const [result, setResult] = useState({});
  const [selected, setSelected] = useState("");
  const [flash, setFlash] = useState("");
  const base = admin
    ? "/admin/tickets"
    : customer
      ? "/Tickets"
      : "/agent/tickets";
  const id = tab + revision;
  useEffect(() => {
    const controller = new AbortController();
    const paths =
      tab === "Tickets"
        ? [
            admin ? base : base + "/my-tickets",
            base + "/dashboard",
            ...(admin ? ["/admin/agents", "/admin/customers"] : []),
          ]
        : tab === "Reports"
          ? [base + "/reports/status", base + "/reports/priority"]
          : ["/admin/" + tab.toLowerCase()];
    Promise.all(paths.map((path) => load(path, controller.signal)))
      .then((data) => {
        if (!controller.signal.aborted) setResult({ id, data });
      })
      .catch((e) => {
        if (!controller.signal.aborted) setResult({ id, error: explain(e) });
      });
    return () => controller.abort();
  }, [id, tab, base, admin]);
  function refresh(message = "", back = false) {
    setFlash(message);
    if (back) setSelected("");
    setRevision((r) => r + 1);
  }
  function go(name) {
    setTab(name);
    setSelected("");
    setFlash("");
  }
  const [rows, stats, agents = [], customers = []] = result.data || [];
  const current = rows?.find((t) => t.id === selected);
  const tabs = admin
    ? ["Tickets", "Agents", "Customers", "Reports"]
    : ["Tickets"];
  return (
    <div className="layout">
      <aside>
        <strong>
          <Headset /> TechSolutions
        </strong>
        <nav>
          {tabs.map((name) => (
            <button
              className={tab === name ? "active" : ""}
              key={name}
              onClick={() => go(name)}
            >
              {name === "Tickets" ? (
                <Ticket />
              ) : name === "Reports" ? (
                <ChartColumn />
              ) : (
                <Users />
              )}
              {name}
            </button>
          ))}
        </nav>
        <footer>
          <b>{user.fullName}</b>
          <div>{user.email}</div>
          <button onClick={() => logout()}>
            <LogOut /> Sign out
          </button>
        </footer>
      </aside>
      <main className="desk">
        <header>
          <div>
            <small>{user.role.toUpperCase()} WORKSPACE</small>
            <h1>
              {tab === "Tickets" && !admin
                ? customer
                  ? "My tickets"
                  : "Assigned tickets"
                : tab}
            </h1>
          </div>
          <div className="row">
            <button
              className="light"
              aria-label="Refresh"
              onClick={() => refresh()}
            >
              <RefreshCw />
            </button>
            {customer && (
              <button
                onClick={() => {
                  setSelected("new");
                  setFlash("");
                }}
              >
                <Plus />
                New ticket
              </button>
            )}
          </div>
        </header>
        {flash && <p role="status">{flash}</p>}
        {result.id !== id ? (
          <p>Loading…</p>
        ) : result.error ? (
          <p role="alert">{result.error}</p>
        ) : tab === "Reports" ? (
          <div className="grid">
            {[rows, stats].map((report, i) => (
              <section key={i}>
                <h2>Tickets by {i ? "priority" : "status"}</h2>
                {!report.length && <p>No tickets yet.</p>}
                {report.map((r) => (
                  <div className="line" key={r.name}>
                    {r.name}{" "}
                    <progress
                      value={r.count}
                      max={report.reduce((s, v) => s + v.count, 0) || 1}
                    />{" "}
                    <b>{r.count}</b>
                  </div>
                ))}
              </section>
            ))}
          </div>
        ) : tab !== "Tickets" ? (
          <Directory key={tab} rows={rows} tab={tab} refresh={refresh} />
        ) : selected === "new" ? (
          <section>
            <button className="light" onClick={() => go(tab)}>
              Cancel
            </button>
            <h2>New ticket</h2>
            <TicketForm refresh={refresh} />
          </section>
        ) : current ? (
          <TicketDetail
            key={current.id}
            ticket={current}
            user={user}
            agents={agents}
            customers={customers}
            back={() => go(tab)}
            refresh={refresh}
          />
        ) : (
          <Queue
            {...{ rows, stats, agents, admin, customers }}
            open={(value) => {
              setSelected(value);
              setFlash("");
            }}
          />
        )}
      </main>
    </div>
  );
}

function Queue({ rows, stats, agents, customers, admin, open }) {
  const [filter, set] = useState({
    search: "",
    status: "",
    priority: "",
    agent: "",
  });
  const [page, jump] = useState(1);
  function change(e) {
    set({ ...filter, [e.target.name]: e.target.value });
    jump(1);
  }
  const names = new Map(
    [...customers, ...agents].map((a) => [a.id, a.fullName]),
  );
  const matches = rows.filter(
    (t) =>
      [t.title, t.description, t.id, names.get(t.customerId)]
        .join(" ")
        .toLowerCase()
        .includes(filter.search.toLowerCase()) &&
      (!filter.status || filter.status === t.status) &&
      (!filter.priority || filter.priority === t.priority) &&
      (!filter.agent || filter.agent === (t.assignedAgentId || "none")),
  );
  return (
    <>
      <div className="metrics">
        {Object.entries(stats).map(([key, value]) => {
          const label = key
            .replace(/Tickets$/, "")
            .replace(/[A-Z]/g, (m) => " " + m)
            .trim();
          const Icon =
            {
              Open: CircleDot,
              "In Progress": Timer,
              "Waiting For Customer": Clock3,
              Resolved: CircleCheckBig,
              Closed: Archive,
              Unassigned: UserRound,
            }[label] || Inbox;
          const content = (
            <>
              <Icon size={20} />
              <b>{value}</b>
              <span>{label === "Total" ? "Total tickets" : label}</span>
            </>
          );
          if (!key.endsWith("Tickets"))
            return (
              <div className="metric" key={key}>
                {content}
              </div>
            );
          const status = statuses.includes(label) ? label : "";
          const agent = label === "Unassigned" ? "none" : "";
          const active =
            filter.status === status &&
            filter.agent === agent &&
            !filter.priority &&
            !filter.search;
          return (
            <button
              key={key}
              className="metric"
              aria-pressed={active}
              onClick={() => {
                set({ status, agent, priority: "", search: "" });
                jump(1);
              }}
            >
              {content}
            </button>
          );
        })}
      </div>
      <section>
        <h2>
          Ticket queue <small>({matches.length})</small>
        </h2>
        <div className="row filters">
          <input
            type="search"
            aria-label="Search tickets"
            name="search"
            value={filter.search}
            placeholder="Search tickets…"
            onChange={change}
          />
          {[statuses, priorities].map((list, i) => (
            <select
              key={i}
              name={i ? "priority" : "status"}
              value={i ? filter.priority : filter.status}
              aria-label={i ? "Priority" : "Status"}
              onChange={change}
            >
              <option value="">All {i ? "priorities" : "statuses"}</option>
              {list.map((x) => (
                <option key={x}>{x}</option>
              ))}
            </select>
          ))}
          {admin && (
            <select
              aria-label="Agent"
              name="agent"
              value={filter.agent}
              onChange={change}
            >
              <option value="">All agents</option>
              <option value="none">Unassigned</option>
              {agents.map((a) => (
                <option key={a.id} value={a.id}>
                  {a.fullName}
                </option>
              ))}
            </select>
          )}
        </div>
        {matches.slice((page - 1) * 10, page * 10).map((t) => (
          <button key={t.id} className="line ticket" onClick={() => open(t.id)}>
            <span>
              {t.title}
              <em>
                #{t.id.slice(0, 8)} · {date(t.createdAt)}{" "}
                {admin &&
                  " · " +
                    names.get(t.customerId) +
                    " / " +
                    (names.get(t.assignedAgentId) || "Unassigned")}
              </em>
            </span>
            <small data-tag={t.priority}>{t.priority}</small>
            <small data-tag={t.status}>{t.status}</small>
          </button>
        ))}
        {!matches.length && (
          <p>
            {rows.length ? "No tickets match your filters." : "No tickets yet."}
          </p>
        )}
        {matches.length > 10 && (
          <div className="row">
            <button disabled={page === 1} onClick={() => jump(page - 1)}>
              Previous
            </button>
            {page} / {Math.ceil(matches.length / 10)}
            <button
              disabled={page * 10 >= matches.length}
              onClick={() => jump(page + 1)}
            >
              Next
            </button>
          </div>
        )}
      </section>
    </>
  );
}

function Directory({ rows, tab, refresh }) {
  const [query, set] = useState("");
  return (
    <section>
      {tab === "Agents" && (
        <details>
          <summary>Add agent</summary>
          <Action url="/admin/agents" label="Create agent" refresh={refresh}>
            <label>
              Full name
              <input name="fullName" required maxLength={50} />
            </label>
            <label>
              Email
              <input name="email" type="email" required />
            </label>
            <label>
              Password
              <input
                name="password"
                type="password"
                autoComplete="new-password"
                minLength={8}
                required
              />
            </label>
          </Action>
        </details>
      )}
      <input
        type="search"
        aria-label="Search users"
        placeholder="Search by name or email"
        onChange={(e) => set(e.target.value)}
      />
      {!rows.length && <p>No accounts yet.</p>}
      {rows
        .filter((u) =>
          (u.fullName + " " + u.email)
            .toLowerCase()
            .includes(query.toLowerCase()),
        )
        .map((u) => (
          <div key={u.id} className="line">
            <span>
              {u.fullName}
              <em>{u.email}</em>
            </span>
            {u.isActive ? "Active" : "Inactive"}
            <Action
              method="patch"
              url={"/admin/agents/" + u.id + "/status"}
              body={{ isActive: !u.isActive }}
              confirmText={"Change access for " + u.email + "?"}
              label={u.isActive ? "Deactivate" : "Activate"}
              refresh={refresh}
            />
          </div>
        ))}
    </section>
  );
}
