import { useEffect, useState } from 'react';
import api from '../api/client';
import { useAuth } from '../context/AuthContext';

export default function EventsPage() {
  const [events, setEvents] = useState([]);
  const [search, setSearch] = useState('');
  const [message, setMessage] = useState('');
  const { user } = useAuth();

  const loadEvents = async () => {
    const { data } = await api.get('/events', { params: search ? { search } : {} });
    setEvents(data);
  };

  useEffect(() => {
    loadEvents();
  }, []);

  const handleBook = async (eventId) => {
    setMessage('');
    try {
      const { data } = await api.post(`/bookings/event/${eventId}`);
      setMessage(`Booking ${data.status === 0 ? 'Confirmed' : 'Waitlisted'} for ${data.eventTitle}.`);
      loadEvents();
    } catch (err) {
      setMessage(err.response?.data?.error || 'Could not book event.');
    }
  };

  return (
    <div>
      <div className="toolbar">
        <h2>Upcoming Events</h2>
        <div className="search-bar">
          <input
            placeholder="Search by title or location..."
            value={search}
            onChange={(e) => setSearch(e.target.value)}
          />
          <button onClick={loadEvents}>Search</button>
        </div>
      </div>
      {message && <p className="notice">{message}</p>}
      {events.length === 0 ? (
        <div className="empty-state">No upcoming events yet. Create one from the Organiser tab.</div>
      ) : (
        <div className="grid">
          {events.map((ev) => (
            <div key={ev.id} className="card">
              <span className="badge">{ev.category}</span>
              <h3>{ev.title}</h3>
              <p className="meta">{ev.description}</p>
              <p className="meta">{ev.location} · {new Date(ev.startDate).toLocaleString()}</p>
              <p className="meta">Seats: {ev.confirmedCount}/{ev.capacity} · Waitlist: {ev.waitlistedCount}</p>
              {user && (
                <button style={{ marginTop: '0.75rem', width: '100%' }} onClick={() => handleBook(ev.id)}>
                  {ev.confirmedCount >= ev.capacity ? 'Join Waitlist' : 'Book Seat'}
                </button>
              )}
            </div>
          ))}
        </div>
      )}
    </div>
  );
}