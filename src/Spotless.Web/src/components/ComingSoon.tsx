import { Card } from './Card';

/** Zaślepka dla zakładki panelu, która nie ma jeszcze strony. */
export function ComingSoon({ title }: { title: string }) {
  return (
    <Card>
      <div className="coming-soon">
        <span className="badge badge-primary">Wkrótce</span>
        <h2>{title}</h2>
        <p className="muted">Ten widok jest w przygotowaniu. Wzór jest w makiecie desktop.</p>
      </div>
    </Card>
  );
}
