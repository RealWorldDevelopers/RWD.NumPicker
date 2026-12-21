import { useEffect, useState } from "react";
import { BrowserRouter, NavLink, Route, Routes } from "react-router-dom";
import { fetchGamesCatalog } from "./api/client";
import { GameAnalysisPage } from "./pages/GameAnalysisPage";
import { HomePage } from "./pages/HomePage";
import { UserGuidePage } from "./pages/UserGuidePage";
import type { GamesCatalogResponse } from "./types/api";

export function App() {
  const [catalog, setCatalog] = useState<GamesCatalogResponse | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const controller = new AbortController();
    fetchGamesCatalog(controller.signal)
      .then((data) => setCatalog(data))
      .catch((err: unknown) => {
        if (err instanceof Error && err.name === "AbortError") return;
        setError(err instanceof Error ? err.message : "Failed to load games catalog.");
      })
      .finally(() => setLoading(false));

    return () => controller.abort();
  }, []);

  return (
    <BrowserRouter>
      <div className="app-shell">
        <header className="topbar">
          <NavLink className="brand" to="/">
            RWD.NumPicker
          </NavLink>
          <nav className="nav-links">
            <NavLink className="nav-link" to="/" end>
              All Games
            </NavLink>
            <NavLink className="nav-link" to="/games/common/mega-millions">
              Mega Millions
            </NavLink>
            <NavLink className="nav-link" to="/games/common/powerball">
              Powerball
            </NavLink>
            <NavLink className="nav-link" to="/games/fl/florida-lotto">
              Florida
            </NavLink>
            <NavLink className="nav-link" to="/games/oh/pick-3">
              Ohio
            </NavLink>
            <NavLink className="nav-link" to="/guide">
              User Guide
            </NavLink>
          </nav>
        </header>

        <main className="main-content">
          <Routes>
            <Route
              path="/"
              element={<HomePage catalog={catalog} loading={loading} error={error} />}
            />
            <Route path="/games/:group/:slug" element={<GameAnalysisPage />} />
            <Route path="/guide" element={<UserGuidePage />} />
          </Routes>
        </main>

        <footer className="footer">
          RWD.NumPicker — Lottery Picks &amp; Statistics (For Entertainment Only)
        </footer>
      </div>
    </BrowserRouter>
  );
}
