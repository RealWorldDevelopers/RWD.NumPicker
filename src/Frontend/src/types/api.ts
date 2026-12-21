export type GameCategory = "Common" | "State";

export interface GameDefinition {
  id: string;
  slug: string;
  name: string;
  category: GameCategory;
  stateCode?: string | null;
  stateName?: string | null;
  minBallValue: number;
  maxBallValue: number;
  ballCount: number;
  hasSpecialBall: boolean;
  specialBallName?: string | null;
  maxSpecialBallValue: number;
  isDailyDraw: boolean;
  drawDays: string[];
  description: string;
  rulesSummary: string;
}

export interface StateGroup {
  stateCode: string;
  stateName: string;
  games: GameDefinition[];
}

export interface GamesCatalogResponse {
  common: GameDefinition[];
  states: StateGroup[];
}

export interface DrawnBall {
  id: number;
  sequence: number;
}

export interface Drawing {
  drawDate: string;
  balls: DrawnBall[];
}

export interface BallStat {
  id: number;
  position: number;
  lastHit: string;
  score: number;
  hitCount: number;
}

export interface PickSuggestion {
  strategyName: string;
  balls: DrawnBall[];
}

export interface GameAnalysisResponse {
  game: GameDefinition;
  nextDrawDate: string;
  dataSourceStatus: "Live" | "Sample" | "Unavailable";
  dataSourceNote?: string | null;
  recentDrawings: Drawing[];
  picks: PickSuggestion[];
  ballStatsByPosition: BallStat[][];
}
