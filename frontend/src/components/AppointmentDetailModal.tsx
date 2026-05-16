import type { AppointmentDetailResponse } from '../api/types';

interface AppointmentDetailModalProps {
  appointment: AppointmentDetailResponse;
  onClose: () => void;
}

export function AppointmentDetailModal({
  appointment,
  onClose,
}: AppointmentDetailModalProps) {
  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal-content" onClick={(e) => e.stopPropagation()}>
        <h2>Appointment Details</h2>
        <dl className="detail-list">
          <dt>Customer</dt>
          <dd>{appointment.customerName}</dd>

          <dt>Haircut Type</dt>
          <dd>{appointment.haircutTypeName}</dd>

          <dt>Duration</dt>
          <dd>{appointment.durationMinutes} minutes</dd>

          <dt>Scheduled</dt>
          <dd>{new Date(appointment.scheduledAt).toLocaleString()}</dd>

          <dt>Created</dt>
          <dd>{new Date(appointment.createdAt).toLocaleString()}</dd>

          <dt>Base Price</dt>
          <dd>₪{appointment.basePriceILS.toFixed(2)}</dd>

          <dt>Discount</dt>
          <dd>{appointment.discountPercentage}%</dd>

          <dt>Discount Amount</dt>
          <dd>₪{appointment.discountAmount.toFixed(2)}</dd>

          <dt>Final Price</dt>
          <dd>₪{appointment.finalPriceILS.toFixed(2)}</dd>
        </dl>
        <button onClick={onClose} className="btn-close">
          Close
        </button>
      </div>
    </div>
  );
}
