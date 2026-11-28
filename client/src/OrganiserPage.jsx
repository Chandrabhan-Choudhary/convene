import { useEffect, useState } from 'react';
import api from '../api/client';

export default function OrganiserPage() {
  const [events, setEvents] = useState([]);
  const [form, setForm] = useState({
    title: '',
    description: '',
    category: 'Tech',
    location: '',
    startDate: '',
    endDate: '',
    capacity: 50,
  });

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
    setForm({ title: '', description: '', category: 'Tech', location: '', startDate: '', endDate: '', capacity: 50 });
    loadEvents();
  };

  const handleDelete = async (id) => {
    await api.delete(`/events/${id}`);
    loadEvents();
  };

  return (
    <div className="split">
      <div className="card">
        <h2>Create Event</h2>
        <form onSubmit={handleCreate}>
          <div className="field">
            <label>Event Title</label>
            <input placeholder="e.g. Cloud Architecture Summit" value={form.title} onChange={(e) => setForm({ ...form, title: e.target.value })} required />
          </div>
          <div className="field">
            <label>Description</label>
            <textarea placeholder="What is this event about?" value={form.description} onChange={(e) => setForm({ ...form, description: e.target.value })} required />
          </div>
          <div className="field">
            <label>Category</label>
            <input value={form.category} onChange={(e) => setForm({ ...form, category: e.target.value })} required />
          </div>
          <div className="field">
            <label>Location</label>
            <input placeholder="Venue or Online" value={form.location} onChange={(e) => setForm({ ...form, location: e.target.value })} required />
          </div>
          <div className="field">
            <label>Start Date & Time</label>
            <input type="datetime-local" value={form.startDate} onChange={(e) => setForm({ ...form, startDate: e.target.value })} required />
          </div>
          <div className="field">
            <label>End Date & Time</label>
            <input type="datetime-local" value={form.endDate} onChange={(e) => setForm({ ...form, endDate: e.target.value })} required />
          </div>
          <div className="field">
            <label>Seat Capacity</label>
            <input type="number" min="1" value={form.capacity} onChange={(e) => setForm({ ...form, capacity: e.target.value })} required />
          </div>
          <button type="submit">Publish Event</button>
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
              <p className="meta">{ev.confirmedCount}/{ev.capacity} confirmed · {ev.waitlistedCount} waitlisted</p>
              <button className="danger" style={{ marginTop: '0.5rem' }} onClick={() => handleDelete(ev.id)}>Delete</button>
            </div>
          ))
        )}
      </div>
    </div>
  );
}