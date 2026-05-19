export interface Match {
  id: number;
  equipe1Id: number;
  equipe2Id: number;
  scoreEquipe1: number;
  scoreEquipe2: number;
  gagnantId: number;
  prochainMatchId: number;
}

export interface Round {
  nom: string;
  matches: Match[];
}

export interface Bracket {
  type: string;
  rounds: Round[];
}