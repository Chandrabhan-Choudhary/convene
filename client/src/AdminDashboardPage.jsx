import { useEffect, useState } from 'react';
import api from '../api/client';

export default function AdminDashboardPage() {
  const [summary, setSummary] = useState(null);

  useEffect(() => {
    api.get('/events/dashboard').then((res) => setSummary(res.data));
  }, []);

  if (!summary) return <p className="meta">Loading dashboard...</p>;

  return (
    <div>
      <h2>Platform Overview</h2>
      <div className="stats-grid">
        <div className="card stat-card"><p className="stat-value">{summary.totalEvents}</p><p className="meta">Total Events</p></div>
        <div className="card stat-card"><p className="stat-value">{summary.publishedEvents}</p><p className="meta">Published Events</p></div>
        <div className="card stat-card"><p className="stat-value">{summary.totalConfirmedBookings}</p><p className="meta">Confirmed Bookings</p></div>
        <div className="card stat-card"><p className="stat-value">{summary.totalWaitlistedBookings}</p><p className="meta">Waitlisted Bookings</p></div>
      </div>
    </div>
  );
}