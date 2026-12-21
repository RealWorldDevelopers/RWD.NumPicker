import { Link } from "react-router-dom";

export function UserGuidePage() {
  return (
    <div>
      <p>
        <Link to="/">← Back to All Games</Link>
      </p>

      <section className="hero">
        <h1>User Guide</h1>
        <p>
          How RWD.NumPicker organizes multi-state and state games, scores historical numbers, and
          generates suggested picks.
        </p>
      </section>

      <section className="section-block">
        <div className="card">
          <h3>1. Common vs. State Sections</h3>
          <p>
            Games are grouped into <strong>Common Games</strong> (multi-state games like Mega
            Millions, Powerball, and Lucky for Life) and <strong>State Sections</strong> (such as{" "}
            <strong>Ohio</strong> and <strong>Florida</strong>) so you can quickly find local
            drawings alongside national jackpots.
          </p>
        </div>
      </section>

      <section className="section-block">
        <div className="card">
          <h3>2. How Ball Scoring Works</h3>
          <p>
            For each ball position, RWD.NumPicker inspects recent historical drawings to compute:
          </p>
          <ul>
            <li>
              <strong>Hit Frequency:</strong> How often the number appeared in that position.
            </li>
            <li>
              <strong>Due Window:</strong> How many drawings typically pass between appearances and
              how overdue (in days or hours for daily draws) the number is relative to the next
              scheduled draw date.
            </li>
            <li>
              <strong>Score:</strong> Combines frequency and overdue offset. Numbers with{" "}
              <code>99999</code> have not appeared in that position during the fetched window.
            </li>
          </ul>
        </div>
      </section>

      <section className="section-block">
        <div className="card">
          <h3>3. Auto-Pick Strategies</h3>
          <ul>
            <li>
              <strong>Zone:</strong> Splits the ball range into equal zones (one per position) and
              picks the top-scoring ball in each zone.
            </li>
            <li>
              <strong>Ascending:</strong> Picks the top-scoring ball for Position 1, then ensures
              each subsequent ball is strictly higher.
            </li>
            <li>
              <strong>Descending:</strong> Works backward from the highest position to ensure a
              valid ascending sequence from right to left.
            </li>
            <li>
              <strong>Best Ball:</strong> Selects the highest-scoring ball for each position (with
              no duplicate balls for lotto-style games, and repeats allowed for Pick 3/4/5).
            </li>
          </ul>
          <p>
            <em>
              Disclaimer: Lottery drawings are independent random events. RWD.NumPicker is for
              entertainment and statistical exploration only.
            </em>
          </p>
        </div>
      </section>
    </div>
  );
}
