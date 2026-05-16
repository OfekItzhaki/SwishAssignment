import { useState, type FormEvent } from 'react';
import { useHaircutTypes } from '../features/appointments/useHaircutTypes';
import type { AppointmentDetailResponse } from '../api/types';

interface AppointmentFormProps {
  onSubmit: (data: { haircutTypeId: number; scheduledAt: string }) => void;
  onCancel: () => void;
  isPending: boolean;
  error: string | null;
  editingAppointment?: AppointmentDetailResponse | null;
}

export function AppointmentForm({
  onSubmit,
  onCancel,
  isPending,
  error,
  editingAppointment,
}: AppointmentFormProps) {
  const { data: haircutTypes, isLoading: typesLoading } = useHaircutTypes();

  const [haircutTypeId, setHaircutTypeId] = useState<string>(
    editingAppointment
      ? String(
          haircutTypes?.find(
            (t) => t.name === editingAppointment.haircutTypeName
          )?.id ?? ''
        )
      : ''
  );
  const [scheduledAt, setScheduledAt] = useState(
    editingAppointment
      ? editingAppointment.scheduledAt.slice(0, 16) // format for datetime-local
      : ''
  );

  function handleSubmit(e: FormEvent) {
    e.preventDefault();
    if (!haircutTypeId || !scheduledAt) return;
    onSubmit({
      haircutTypeId: Number(haircutTypeId),
      scheduledAt: new Date(scheduledAt).toISOString(),
    });
  }

  if (typesLoading) return <p>Loading services...</p>;

  if (!haircutTypes || haircutTypes.length === 0) {
    return <p>No grooming services are currently available.</p>;
  }

  const isEditing = !!editingAppointment;

  return (
    <form className="appointment-form" onSubmit={handleSubmit}>
      <h3>{isEditing ? 'Edit Appointment' : 'New Appointment'}</h3>
      <div className="form-group">
        <label htmlFor="haircutType">Haircut Type</label>
        <select
          id="haircutType"
          value={haircutTypeId}
          onChange={(e) => setHaircutTypeId(e.target.value)}
          required
        >
          <option value="">Select a service...</option>
          {haircutTypes.map((type) => (
            <option key={type.id} value={type.id}>
              {type.name} — {type.durationMinutes}min — ₪{type.basePriceILS.toFixed(2)}
            </option>
          ))}
        </select>
      </div>
      <div className="form-group">
        <label htmlFor="scheduledAt">Date & Time</label>
        <input
          id="scheduledAt"
          type="datetime-local"
          value={scheduledAt}
          onChange={(e) => setScheduledAt(e.target.value)}
          required
          min={new Date().toISOString().slice(0, 16)}
        />
      </div>
      {error && <p className="error-message">{error}</p>}
      <div className="form-actions">
        <button type="submit" disabled={isPending}>
          {isPending ? 'Saving...' : isEditing ? 'Update' : 'Create'}
        </button>
        <button type="button" onClick={onCancel} className="btn-secondary">
          Cancel
        </button>
      </div>
    </form>
  );
}
