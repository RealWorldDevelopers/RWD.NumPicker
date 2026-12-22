import { useEffect, useState } from "react";
import { Link, useParams } from "react-router-dom";
import { fetchGameAnalysis } from "../api/client";
import type { GameAnalysisResponse } from "../types/api";

export function GameAnalysisPage() {
  const { group = "", slug = "" } = useParams();
  const [analysis, setAnalysis] = useState<GameAnalysisResponse | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [selectedPosition, setSelectedPosition] = useState(0);

  useEffect(() => {
    const controller = new AbortController();
    setLoading(true);
    setError(null);
    setSelectedPosition(0);

    fetchGameAnalysis(group, slug, controller.signal)
      .then((data) => setAnalysis(data))
      .catch((err: unknown) => {
        if (err instanceof Error && err.name === "AbortError") return;
        setError(err instanceof Error ? err.message : "Failed to load game analysis.");
      })
      .finally(() => setLoading(false));

    return () => controller.abort();
  }, [group, slug]);

  if (loading) {
    return <p>Loading game analysis...</p>;
  }

  if (error || !analysis) {
    return (
      <div>
        <p className="notice">{error ?? "Game not found."}</p>
        <Link to="/">← Back to Games</Link>
      </div>
    );
  }

  const { game, nextDrawDate, dataSourceStatus, dataSourceNote, picks, recentDrawings, ballStatsByPosition } =
    analysis;

  const statusClass =
    dataSourceStatus === "Live"
      ? "badge-live"
      : dataSourceStatus === "Sample"
        ? "badge-sample"
        : "badge-unavailable";

  const positionStats = ballStatsByPosition[selectedPosition] ?? [];
  const sortedStats = [...positionStats]
    .sort((a, b) => {
      const aUnseen = a.score >= 99999;
      const bUnseen = b.score >= 99999;
      if (aUnseen !== bUnseen) return aUnseen ? 1 : -1;
      if (b.score !== a.score) return b.score - a.score;
      return b.hitCount - a.hitCount;
    })
    .slice(0, 20);

  return (
    <div>
      <p>
        <Link to="/">← Back to All Games</Link>
      </p>

      <section className="hero">
        <div className="section-header">
          <h1>{game.name}</h1>
          <span className={`badge ${statusClass}`}>{dataSourceStatus} Data</span>
          {game.stateName && <span className="badge">{game.stateName}</span>}
        </div>
        <p>{game.rulesSummary}</p>
        <p>
          <strong>Next Draw:</strong> {new Date(nextDrawDate).toLocaleString()}
        </p>
      </section>

      {dataSourceNote && <div className="notice">{dataSourceNote}</div>}

      <section className="section-block">
        <h2>Suggested Auto-Picks</h2>
        <div className="card-grid">
          {picks.map((pick) => (
            <div className="card" key={pick.strategyName}>
              <h3>{pick.strategyName}</h3>
              <div className="ball-row">
                {pick.balls.map((ball) => {
                  const isSpecial = game.hasSpecialBall && ball.sequence > game.ballCount;
                  return (
                    <span
                      key={`${pick.strategyName}-${ball.sequence}`}
                      className={`ball ${isSpecial ? "ball-special" : ""}`}
                      title={isSpecial ? game.specialBallName ?? "Special Ball" : `Ball ${ball.sequence}`}
                    >
                      {ball.id.toString().padStart(game.minBallValue === 0 ? 1 : 2, "0")}
                    </span>
                  );
                })}
              </div>
            </div>
          ))}
        </div>
      </section>

      <section className="section-block">
        <h2>Positional Ball Statistics</h2>
        <div className="tabs">
          {ballStatsByPosition.map((_, idx) => {
            const label =
              game.hasSpecialBall && idx === game.ballCount
                ? game.specialBallName ?? "Special"
                : `Ball ${idx + 1}`;
            return (
              <button
                type="button"
                key={label}
                className={`tab-btn ${selectedPosition === idx ? "active" : ""}`}
                onClick={() => setSelectedPosition(idx)}
              >
                {label}
              </button>
            );
          })}
        </div>

        <table className="data-table">
          <thead>
            <tr>
              <th>Ball</th>
              <th>Score (Higher = Better)</th>
              <th>Hits</th>
              <th>Last Hit</th>
            </tr>
          </thead>
          <tbody>
            {sortedStats.map((stat) => (
              <tr key={`${stat.position}-${stat.id}`}>
                <td>{stat.id.toString().padStart(game.minBallValue === 0 ? 1 : 2, "0")}</td>
                <td>{stat.score >= 99999 ? "No hits in window" : stat.score.toFixed(1)}</td>
                <td>{stat.hitCount}</td>
                <td>
                  {stat.hitCount > 0 ? new Date(stat.lastHit).toLocaleDateString() : "—"}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </section>

      <section className="section-block">
        <h2>Recent Drawings ({recentDrawings.length})</h2>
        <table className="data-table">
          <thead>
            <tr>
              <th>Draw Date</th>
              <th>Winning Numbers</th>
            </tr>
          </thead>
          <tbody>
            {recentDrawings.slice(0, 10).map((draw, idx) => (
              <tr key={`${draw.drawDate}-${idx}`}>
                <td>{new Date(draw.drawDate).toLocaleDateString()}</td>
                <td>
                  <div className="ball-row">
                    {draw.balls.map((ball) => {
                      const isSpecial = game.hasSpecialBall && ball.sequence > game.ballCount;
                      return (
                        <span
                          key={`${idx}-${ball.sequence}`}
                          className={`ball ${isSpecial ? "ball-special" : ""}`}
                        >
                          {ball.id.toString().padStart(game.minBallValue === 0 ? 1 : 2, "0")}
                        </span>
                      );
                    })}
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </section>
    </div>
  );
}
