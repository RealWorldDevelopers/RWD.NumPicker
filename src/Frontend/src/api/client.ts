import type { GameAnalysisResponse, GamesCatalogResponse } from "../types/api";

export async function fetchGamesCatalog(signal?: AbortSignal): Promise<GamesCatalogResponse> {
  const response = await fetch("/api/games", { signal });
  if (!response.ok) {
    throw new Error(`Failed to load games catalog (${response.status})`);
  }
  return response.json();
}

export async function fetchGameAnalysis(
  group: string,
  slug: string,
  signal?: AbortSignal
): Promise<GameAnalysisResponse> {
  const response = await fetch(
    `/api/games/${encodeURIComponent(group)}/${encodeURIComponent(slug)}/analysis`,
    { signal }
  );
  if (!response.ok) {
    throw new Error(`Failed to load analysis for ${group}/${slug} (${response.status})`);
  }
  return response.json();
}
