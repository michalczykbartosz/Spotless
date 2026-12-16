import { useId, useState, type FormEvent } from 'react';
import './components.css';

const GUID = /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i;

interface DevIdFieldProps {
  label: string;
  value: string;
  onLoad: (id: string) => void;
  hint?: string;
}

/** Pole „ID … (dev)” + przycisk „Wczytaj”. Do czasu logowania zastępuje wybór użytkownika / firmy. */
export function DevIdField({ label, value, onLoad, hint }: DevIdFieldProps) {
  const inputId = useId();
  const [draft, setDraft] = useState(value);
  const valid = GUID.test(draft.trim());

  const submit = (e: FormEvent) => {
    e.preventDefault();
    if (valid) onLoad(draft.trim());
  };

  return (
    <form className="dev-id" onSubmit={submit}>
      <div className="field">
        <label htmlFor={inputId}>
          {label} <span className="badge">dev</span>
        </label>
        <div className="row">
          <input
            id={inputId}
            className="input mono dev-id-input"
            placeholder="00000000-0000-0000-0000-000000000000"
            value={draft}
            onChange={(e) => setDraft(e.target.value)}
          />
          <button type="submit" className="btn btn-primary" disabled={!valid}>
            Wczytaj
          </button>
        </div>
        {hint && <small className="muted">{hint}</small>}
        {draft && !valid && <small className="dev-id-error">To nie wygląda na GUID.</small>}
      </div>
    </form>
  );
}
