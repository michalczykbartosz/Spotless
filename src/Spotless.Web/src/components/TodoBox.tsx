import './components.css';

/** Szara ramka „Do zrobienia (jutro)”: co z makiety ma jeszcze trafić na stronę. */
export function TodoBox({ items }: { items: string[] }) {
  return (
    <aside className="todo-box">
      <h3>Do zrobienia (jutro)</h3>
      <ul>
        {items.map((item) => (
          <li key={item}>{item}</li>
        ))}
      </ul>
    </aside>
  );
}
