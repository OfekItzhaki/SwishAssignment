import type { AppointmentDetailResponse } from '../api/types';
import { useAuth } from '../hooks/useAuth';

interface AppointmentTableProps {
  appointments: AppointmentDetailResponse[];
  onRowClick: (appointment: AppointmentDetailResponse) => void;
  onEdit: (appointment: AppointmentDetailResponse) => void;
  onDelete: (appointmentId: number) => void;
}

export function AppointmentTable({
  appointments,
  onRowClick,
  onEdit,
  onDelete,
}: AppointmentTableProps) {
  const { customerId } = useAuth();

  if (appointments.length === 0) {
    return <p className="empty-state">No appointments found.</p>;
  }

  return (
    <table className="appointment-table">
      <thead>
        <tr>
          <th>Customer</th>
          <th>Scheduled</th>
          <th>Haircut Type</th>
          <th>Base Price (₪)</th>
          <th>Final Price (₪)</th>
          <th>Actions</th>
        </tr>
      </thead>
      <tbody>
        {appointments.map((apt) => (
          <tr
            key={apt.appointmentId}
            onClick={() => onRowClick(apt)}
            className="clickable-row"
          >
            <td>{apt.customerName}</td>
            <td>{new Date(apt.scheduledAt).toLocaleString()}</td>
            <td>{apt.haircutTypeName}</td>
            <td>{apt.basePriceILS.toFixed(2)}</td>
            <td>{apt.finalPriceILS.toFixed(2)}</td>
            <td>
              {apt.customerId === customerId && (
                <span className="action-buttons">
                  <button
                    onClick={(e) => {
                      e.stopPropagation();
                      onEdit(apt);
                    }}
                    className="btn-small"
                  >
                    Edit
                  </button>
                  <button
                    onClick={(e) => {
                      e.stopPropagation();
                      onDelete(apt.appointmentId);
                    }}
                    className="btn-small btn-danger"
                  >
                    Delete
                  </button>
                </span>
              )}
            </td>
          </tr>
        ))}
      </tbody>
    </table>
  );
}
