import './components.css';

/** Prosty wskaźnik ładowania. */
export function Loader({ text = 'Ładowanie…' }: { text?: string }) {
  return (
    <div className="loader" role="status">
      <span className="loader-dot" />
      {text}
    </div>
  );
}
