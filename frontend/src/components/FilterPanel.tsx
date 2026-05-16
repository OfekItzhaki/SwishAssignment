import { useState, useEffect, useRef } from 'react';

interface FilterValues {
  customerName: string;
  fromDate: string;
  toDate: string;
}

interface FilterPanelProps {
  onFilter: (filters: FilterValues) => void;
}

export function FilterPanel({ onFilter }: FilterPanelProps) {
  const [customerName, setCustomerName] = useState('');
  const [fromDate, setFromDate] = useState('');
  const [toDate, setToDate] = useState('');
  const debounceRef = useRef<ReturnType<typeof setTimeout> | null>(null);

  // Auto-filter on name typing (debounced 300ms)
  useEffect(() => {
    if (debounceRef.current) clearTimeout(debounceRef.current);
    debounceRef.current = setTimeout(() => {
      onFilter({ customerName, fromDate, toDate });
    }, 300);
    return () => {
      if (debounceRef.current) clearTimeout(debounceRef.current);
    };
  }, [customerName, fromDate, toDate, onFilter]);

  function handleClear() {
    setCustomerName('');
    setFromDate('');
    setToDate('');
  }

  return (
    <div className="filter-panel">
      <div className="filter-group">
        <label htmlFor="filter-name">Customer Name</label>
        <input
          id="filter-name"
          type="text"
          value={customerName}
          onChange={(e) => setCustomerName(e.target.value)}
          placeholder="Search by name..."
        />
      </div>
      <div className="filter-group">
        <label htmlFor="filter-from">From Date</label>
        <input
          id="filter-from"
          type="date"
          value={fromDate}
          onChange={(e) => setFromDate(e.target.value)}
        />
      </div>
      <div className="filter-group">
        <label htmlFor="filter-to">To Date</label>
        <input
          id="filter-to"
          type="date"
          value={toDate}
          onChange={(e) => setToDate(e.target.value)}
        />
      </div>
      <div className="filter-actions">
        <button type="button" onClick={handleClear} className="btn-secondary">
          Clear
        </button>
      </div>
    </div>
  );
}
