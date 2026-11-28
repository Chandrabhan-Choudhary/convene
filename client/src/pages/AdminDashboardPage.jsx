import { useEffect, useState } from 'react';
import api from '../api/client';

export default function AdminDashboardPage() {
  const [summary, setSummary] = useState(null);

  useEffect(() => {
    api.get('/events/dashboard').then((res) => setSummary(res.data));
  }, []);

  if (!summary) return <p>Loading dashboard...</p>;

  return (
    <div>
      <h2>Platform Overview</h2>
      <div className="grid">
        <div className="card"><h3>{summary.totalEvents}</h3><p className="meta">Total Events</p></div>
        <div className="card"><h3>{summary.publishedEvents}</h3><p className="meta">Published Events</p></div>
        <div className="card"><h3>{summary.totalConfirmedBookings}</h3><p className="meta">Confirmed Bookings</p></div>
        <div className="card"><h3>{summary.totalWaitlistedBookings}</h3><p className="meta">Waitlisted Bookings</p></div>
      </div>
    </div>
  );
}