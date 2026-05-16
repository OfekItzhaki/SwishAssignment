import { useState, useCallback } from 'react';
import { useAuth } from '../hooks/useAuth';
import { useAppointments } from '../features/appointments/useAppointments';
import { useCreateAppointment } from '../features/appointments/useCreateAppointment';
import { useEditAppointment } from '../features/appointments/useEditAppointment';
import { useDeleteAppointment } from '../features/appointments/useDeleteAppointment';
import { AppointmentTable } from '../components/AppointmentTable';
import { AppointmentDetailModal } from '../components/AppointmentDetailModal';
import { AppointmentForm } from '../components/AppointmentForm';
import { FilterPanel } from '../components/FilterPanel';
import { ApiError } from '../api/client';
import type { AppointmentDetailResponse } from '../api/types';

interface Filters {
  customerName: string;
  fromDate: string;
  toDate: string;
}

export function DashboardPage() {
  const { firstName, logout } = useAuth();

  const [filters, setFilters] = useState<Filters>({
    customerName: '',
    fromDate: '',
    toDate: '',
  });
  const [selectedAppointment, setSelectedAppointment] =
    useState<AppointmentDetailResponse | null>(null);
  const [showForm, setShowForm] = useState(false);
  const [editingAppointment, setEditingAppointment] =
    useState<AppointmentDetailResponse | null>(null);

  const { data: appointments, isLoading, error: fetchError } = useAppointments({
    customerName: filters.customerName || undefined,
    fromDate: filters.fromDate || undefined,
    toDate: filters.toDate || undefined,
  });

  const createMutation = useCreateAppointment();
  const editMutation = useEditAppointment();
  const deleteMutation = useDeleteAppointment();

  function handleCreate(data: { haircutTypeId: number; scheduledAt: string }) {
    createMutation.mutate(data, {
      onSuccess: () => setShowForm(false),
    });
  }

  function handleEdit(data: { haircutTypeId: number; scheduledAt: string }) {
    if (!editingAppointment) return;
    editMutation.mutate(
      { id: editingAppointment.appointmentId, data },
      { onSuccess: () => setEditingAppointment(null) }
    );
  }

  function handleDelete(appointmentId: number) {
    if (!confirm('Are you sure you want to delete this appointment?')) return;
    deleteMutation.mutate(appointmentId);
  }

  function getFormError(): string | null {
    const mutation = editingAppointment ? editMutation : createMutation;
    if (mutation.error instanceof ApiError) return mutation.error.detail;
    if (mutation.error) return 'Something went wrong.';
    return null;
  }

  return (
    <div className="dashboard">
      <header className="dashboard-header">
        <h1>Dog Grooming Queue</h1>
        <div className="header-actions">
          <span>Hello, {firstName}</span>
          <button onClick={logout} className="btn-secondary">
            Logout
          </button>
        </div>
      </header>

      <FilterPanel onFilter={useCallback((f: Filters) => setFilters(f), [])} />

      <div className="dashboard-actions">
        <button onClick={() => setShowForm(true)}>+ New Appointment</button>
      </div>

      {showForm && (
        <AppointmentForm
          onSubmit={handleCreate}
          onCancel={() => {
            setShowForm(false);
            createMutation.reset();
          }}
          isPending={createMutation.isPending}
          error={getFormError()}
        />
      )}

      {editingAppointment && (
        <AppointmentForm
          onSubmit={handleEdit}
          onCancel={() => {
            setEditingAppointment(null);
            editMutation.reset();
          }}
          isPending={editMutation.isPending}
          error={getFormError()}
          editingAppointment={editingAppointment}
        />
      )}

      {isLoading && <p>Loading appointments...</p>}

      {fetchError && (
        <p className="error-message">
          Could not load appointments. Please try again later.
        </p>
      )}

      {deleteMutation.error && (
        <p className="error-message">
          {deleteMutation.error instanceof ApiError
            ? deleteMutation.error.detail
            : 'Failed to delete appointment.'}
        </p>
      )}

      {appointments && (
        <AppointmentTable
          appointments={appointments}
          onRowClick={setSelectedAppointment}
          onEdit={(apt) => setEditingAppointment(apt)}
          onDelete={handleDelete}
        />
      )}

      {selectedAppointment && (
        <AppointmentDetailModal
          appointment={selectedAppointment}
          onClose={() => setSelectedAppointment(null)}
        />
      )}
    </div>
  );
}
