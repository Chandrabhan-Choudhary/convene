import { useEffect, useState } from 'react';
import api from '../api/client';

const STATUS_LABELS = ['Confirmed', 'Waitlisted', 'Cancelled'];

export default function MyBookingsPage() {
  const [bookings, setBookings] = useState([]);
  const [notifications, setNotifications] = useState([]);

  const loadData = async () => {
    const [bRes, nRes] = await Promise.all([
      api.get('/bookings/my'),
      api.get('/bookings/notifications'),
    ]);
    setBookings(bRes.data);
    setNotifications(nRes.data);
  };

  useEffect(() => {
    loadData();
  }, []);

  const cancelBooking = async (id) => {
    await api.delete(`/bookings/${id}`);
    loadData();
  };

  return (
    <div className="split">
      <div>
        <h2>My Bookings</h2>
        {bookings.map((b) => (
          <div key={b.id} className="card">
            <h3>{b.eventTitle}</h3>
            <p className="meta">Status: <strong>{STATUS_LABELS[b.status]}</strong></p>
            {b.status !== 2 && (
              <button className="danger" onClick={() => cancelBooking(b.id)}>Cancel Booking</button>
            )}
          </div>
        ))}
      </div>
      <div>
        <h2>Notifications</h2>
        {notifications.map((n) => (
          <div key={n.id} className="card">
            <p>{n.message}</p>
            <p className="meta">{new Date(n.createdAt).toLocaleString()}</p>
          </div>
        ))}
      </div>
    </div>
  );
}