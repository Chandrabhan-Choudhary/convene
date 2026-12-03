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

const toDateTimeLocal = (iso) => (iso ? iso.slice(0, 16) : '');

export default function OrganiserPage() {
  const [events, setEvents] = useState([]);
  const [form, setForm] = useState(INITIAL_FORM);
  const [editingId, setEditingId] = useState(null);

  const loadEvents = async () => {
    const { data } = await api.get('/events');
    setEvents(data);
  };

  useEffect(() => {
    let cancelled = false;
    api.get('/events').then(({ data }) => {
      if (!cancelled) setEvents(data);
    });
    return () => {
      cancelled = true;
    };
  }, []);

  const handleSubmit = async (e) => {
    e.preventDefault();
    const payload = { ...form, capacity: Number(form.capacity) };

    if (editingId) {
      await api.put(`/events/${editingId}`, payload);
      setEditingId(null);
    } else {
      await api.post('/events', payload);
    }

    setForm(INITIAL_FORM);
    loadEvents();
  };

  const handleEdit = (ev) => {
    setEditingId(ev.id);
    setForm({
      title: ev.title || '',
      description: ev.description || '',
      category: ev.category || 'Tech',
      location: ev.location || '',
      startDate: toDateTimeLocal(ev.startDate),
      endDate: toDateTimeLocal(ev.endDate),
      capacity: ev.capacity || 50,
    });
    window.scrollTo({ top: 0, behavior: 'smooth' });
  };

  const handleCancelEdit = () => {
    setEditingId(null);
    setForm(INITIAL_FORM);
  };

  const handleDelete = async (id) => {
    await api.delete(`/events/${id}`);
    if (editingId === id) handleCancelEdit();
    loadEvents();
  };

  return (
    <div className="split">
      <div className="card">
        <h2 style={{ marginBottom: '16px' }}>
          {editingId ? 'Edit Event' : 'Create Event'}
        </h2>
        <form onSubmit={handleSubmit}>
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

          <div style={{ display: 'flex', gap: '8px', marginTop: '4px' }}>
            <button type="submit" style={{ flex: 1 }}>
              {editingId ? 'Update Event' : 'Publish Event'}
            </button>
            {editingId && (
              <button
                type="button"
                onClick={handleCancelEdit}
                style={{ background: '#374151', color: '#f9fafb' }}
              >
                Cancel
              </button>
            )}
          </div>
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
              <div style={{ display: 'flex', gap: '8px', marginTop: '0.5rem' }}>
                <button
                  type="button"
                  style={{ background: '#374151', color: '#f9fafb' }}
                  onClick={() => handleEdit(ev)}
                >
                  Edit
                </button>
                <button className="danger" onClick={() => handleDelete(ev.id)}>
                  Delete
                </button>
              </div>
            </div>
          ))
        )}
      </div>
    </div>
  );
}