import type { Bracket } from "../../Models/Bracket";

export function mapBracket(raw: any): Bracket {
    const parsed = typeof raw === "string" ? JSON.parse(raw) : raw;
    return {
        type: parsed.Type,
        rounds: parsed.Rounds?.map((round: any) => ({
            nom: round.Nom,
            matches: round.Matches?.map((match: any) => ({
                id: match.Id,
                equipe1Id: match.Equipe1Id,
                equipe2Id: match.Equipe2Id,
                scoreEquipe1: match.ScoreEquipe1,
                scoreEquipe2: match.ScoreEquipe2,
                gagnantId: match.GagnantId,
                prochainMatchId: match.ProchainMatchId
            })) ?? []
        })) ?? []
    };
}