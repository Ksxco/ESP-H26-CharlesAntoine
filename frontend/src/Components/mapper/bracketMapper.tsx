import type { Bracket } from "../../Models/Bracket";

export function mapBracket(raw: any): Bracket {
    console.log("Mapping RAW bracket:", raw);
    console.log("Type of RAW bracket:", raw.Type);
    console.log("Rounds of RAW bracket:", raw.Rounds);

    return {
        type: raw.Type,
        rounds: raw.Rounds?.map((round: any) => ({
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