import { useEffect, useState } from 'react';
import Header from './components/Header';
import BowlerTable from './components/BowlerTable';
import type { Bowler } from './types/bowler';

export default function App() {
  const [bowlers, setBowlers] = useState<Bowler[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    async function loadBowlers() {
      try {
        const response = await fetch('/api/bowlers');

        if (!response.ok) {
          throw new Error('Failed to load bowler data.');
        }

        const data: Bowler[] = await response.json();
        setBowlers(data);
      } catch {
        setError('Unable to load the bowling league data right now.');
      } finally {
        setLoading(false);
      }
    }

    loadBowlers();
  }, []);

  return (
    <main className="page-shell">
      <Header />
      <section className="content-card">
        {loading ? <p className="status-message">Loading bowlers...</p> : null}
        {error ? <p className="status-message error">{error}</p> : null}
        {!loading && !error ? <BowlerTable bowlers={bowlers} /> : null}
      </section>
    </main>
  );
}
