import { useEffect, useRef, useState } from "react";
import { BrowserRouter, NavLink, Route, Routes, useLocation } from "react-router-dom";
import { fetchGamesCatalog } from "./api/client";
import { GameAnalysisPage } from "./pages/GameAnalysisPage";
import { HomePage } from "./pages/HomePage";
import { UserGuidePage } from "./pages/UserGuidePage";
import type { GameDefinition, GamesCatalogResponse } from "./types/api";

interface StateMenuProps {
  label: string;
  stateCode: string;
  games: GameDefinition[];
  isOpen: boolean;
  onToggle: () => void;
  onClose: () => void;
}

function StateDropdown({ label, stateCode, games, isOpen, onToggle, onClose }: StateMenuProps) {
  const { pathname } = useLocation();
  const isStateActive = pathname.toLowerCase().startsWith(`/games/${stateCode.toLowerCase()}/`);

  return (
    <div className="nav-dropdown">
      <button
        type="button"
        className={`nav-link nav-dropdown-trigger ${isStateActive ? "active" : ""}`}
        aria-expanded={isOpen}
        onClick={onToggle}
      >
        {label} ▾
      </button>
      {isOpen && (
        <div className="nav-dropdown-menu" role="menu">
          {games.length === 0 ? (
            <span className="nav-dropdown-empty">Loading...</span>
          ) : (
            games.map((game) => (
              <NavLink
                key={game.id}
                className="nav-dropdown-item"
                to={`/games/${stateCode.toLowerCase()}/${game.slug}`}
                onClick={onClose}
                role="menuitem"
              >
                {game.name}
              </NavLink>
            ))
          )}
        </div>
      )}
    </div>
  );
}

function AppShell({
  catalog,
  loading,
  error
}: {
  catalog: GamesCatalogResponse | null;
  loading: boolean;
  error: string | null;
}) {
  const [openMenu, setOpenMenu] = useState<string | null>(null);
  const navRef = useRef<HTMLElement | null>(null);
  const { pathname } = useLocation();

  useEffect(() => {
    setOpenMenu(null);
  }, [pathname]);

  useEffect(() => {
    function handleOutsideClick(event: MouseEvent) {
      if (navRef.current && !navRef.current.contains(event.target as Node)) {
        setOpenMenu(null);
      }
    }
    function handleEscape(event: KeyboardEvent) {
      if (event.key === "Escape") {
        setOpenMenu(null);
      }
    }
    document.addEventListener("mousedown", handleOutsideClick);
    document.addEventListener("keydown", handleEscape);
    return () => {
      document.removeEventListener("mousedown", handleOutsideClick);
      document.removeEventListener("keydown", handleEscape);
    };
  }, []);

  return (
    <div className="app-shell">
      <header className="topbar">
        <NavLink className="brand" to="/">
          RWD.NumPicker
        </NavLink>
        <nav className="nav-links" ref={navRef}>
          <NavLink className="nav-link" to="/" end>
            All Games
          </NavLink>
          <NavLink className="nav-link" to="/games/common/mega-millions">
            Mega Millions
          </NavLink>
          <NavLink className="nav-link" to="/games/common/powerball">
            Powerball
          </NavLink>
          {(catalog?.states ?? []).map((stateGroup) => (
            <StateDropdown
              key={stateGroup.stateCode}
              label={stateGroup.stateName}
              stateCode={stateGroup.stateCode}
              games={stateGroup.games}
              isOpen={openMenu === stateGroup.stateCode}
              onToggle={() =>
                setOpenMenu((prev) => (prev === stateGroup.stateCode ? null : stateGroup.stateCode))
              }
              onClose={() => setOpenMenu(null)}
            />
          ))}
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
  );
}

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
      <AppShell catalog={catalog} loading={loading} error={error} />
    </BrowserRouter>
  );
}
