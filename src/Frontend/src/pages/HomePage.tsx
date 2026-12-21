import { Link } from "react-router-dom";
import type { GamesCatalogResponse } from "../types/api";

interface HomePageProps {
  catalog: GamesCatalogResponse | null;
  loading: boolean;
  error: string | null;
}

export function HomePage({ catalog, loading, error }: HomePageProps) {
  if (loading) {
    return <p>Loading lottery games...</p>;
  }

  if (error || !catalog) {
    return <p className="notice">{error ?? "Unable to load games catalog."}</p>;
  }

  return (
    <div>
      <section className="hero">
        <h1>RWD.NumPicker</h1>
        <p>
          Explore multi-state and state-specific lottery games, positional ball statistics, and
          auto-generated number picks.
        </p>
      </section>

      <section className="section-block" id="common">
        <div className="section-header">
          <h2>Common Games</h2>
          <span className="badge">Multi-State</span>
        </div>
        <div className="card-grid">
          {catalog.common.map((game) => (
            <article className="card" key={game.id}>
              <h3>{game.name}</h3>
              <p>{game.description}</p>
              <Link className="card-link" to={`/games/common/${game.slug}`}>
                View Picks &amp; Stats →
              </Link>
            </article>
          ))}
        </div>
      </section>

      {catalog.states.map((stateGroup) => (
        <section
          className="section-block"
          key={stateGroup.stateCode}
          id={`state-${stateGroup.stateCode.toLowerCase()}`}
        >
          <div className="section-header">
            <h2>{stateGroup.stateName}</h2>
            <span className="badge">{stateGroup.stateCode}</span>
          </div>
          <div className="card-grid">
            {stateGroup.games.map((game) => (
              <article className="card" key={game.id}>
                <h3>{game.name}</h3>
                <p>{game.description}</p>
                <Link
                  className="card-link"
                  to={`/games/${stateGroup.stateCode.toLowerCase()}/${game.slug}`}
                >
                  View Picks &amp; Stats →
                </Link>
              </article>
            ))}
          </div>
        </section>
      ))}
    </div>
  );
}
