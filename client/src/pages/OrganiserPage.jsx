import { useEffect, useState } from 'react';
import api from '../api/client';

const INITIAL_FORM = {
  title: '',
  description: '',
  category: 'Tech',
  location: '',
  startDate: '',
  endDate: '',
  capacity: 50,
};

const labelStyle = {
  display: 'block',
  fontSize: '0.85rem',
  color: '#9ca3af',
  marginBottom: '4px',
};

const inputStyle = {
  width: '100%',
  boxSizing: 'border-box',
  padding: '10px 12px',
  marginBottom: '12px',
  borderRadius: '6px',
  border: '1px solid #374151',
  background: '#111827',
  color: '#f9fafb',
  fontFamily: 'inherit',
  colorScheme: 'dark',
};

export default function OrganiserPage() {
  const [events, setEvents] = useState([]);
  const [form, setForm] = useState(INITIAL_FORM);

  const loadEvents = async () => {
    const { data } = await api.get('/events');
    setEvents(data);
  };

  useEffect(() => {
    loadEvents();
  }, []);

  const handleCreate = async (e) => {
    e.preventDefault();
    await api.post('/events', { ...form, capacity: Number(form.capacity) });
    setForm(INITIAL_FORM);
    loadEvents();
  };

  const handleDelete = async (id) => {
    await api.delete(`/events/${id}`);
    loadEvents();
  };

  return (
    <div className="split">
      <div className="card">
        <h2 style={{ marginBottom: '16px' }}>Create Event</h2>
        <form onSubmit={handleCreate}>
          <label style={labelStyle}>Title</label>
          <input
            style={inputStyle}
            placeholder="Event title"
            value={form.title}
            onChange={(e) => setForm({ ...form, title: e.target.value })}
            required
          />

          <label style={labelStyle}>Description</label>
          <textarea
            style={inputStyle}
            rows={3}
            placeholder="Short description"
            value={form.description}
            onChange={(e) => setForm({ ...form, description: e.target.value })}
            required
          />

          <label style={labelStyle}>Category</label>
          <input
            style={inputStyle}
            placeholder="Conference, Workshop, Tech..."
            value={form.category}
            onChange={(e) => setForm({ ...form, category: e.target.value })}
            required
          />

          <label style={labelStyle}>Location</label>
          <input
            style={inputStyle}
            placeholder="Venue or Online"
            value={form.location}
            onChange={(e) => setForm({ ...form, location: e.target.value })}
            required
          />

          <label style={labelStyle}>Start Date & Time</label>
          <input
            style={inputStyle}
            type="datetime-local"
            value={form.startDate}
            onChange={(e) => setForm({ ...form, startDate: e.target.value })}
            required
          />

          <label style={labelStyle}>End Date & Time</label>
          <input
            style={inputStyle}
            type="datetime-local"
            value={form.endDate}
            onChange={(e) => setForm({ ...form, endDate: e.target.value })}
            required
          />

          <label style={labelStyle}>Capacity</label>
          <input
            style={inputStyle}
            type="number"
            min="1"
            value={form.capacity}
            onChange={(e) => setForm({ ...form, capacity: e.target.value })}
            required
          />

          <button type="submit" style={{ width: '100%', marginTop: '4px' }}>
            Publish Event
          </button>
        </form>
      </div>

      <div>
        <h2>Manage Events</h2>
        {events.length === 0 ? (
          <div className="empty-state">No events created yet.</div>
        ) : (
          events.map((ev) => (
            <div key={ev.id} className="card">
              <span className="badge">{ev.category}</span>
              <h3>{ev.title}</h3>
              <p className="meta">
                {ev.confirmedCount}/{ev.capacity} confirmed · {ev.waitlistedCount} waitlisted
              </p>
              <button
                className="danger"
                style={{ marginTop: '0.5rem' }}
                onClick={() => handleDelete(ev.id)}
              >
                Delete
              </button>
            </div>
          ))
        )}
      </div>
    </div>
  );
}