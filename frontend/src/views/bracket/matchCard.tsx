import { useEffect, useState } from "react";
import styles from "../../Components/css/bracket.module.css";
import { TeamRow } from "./teamRow";
import { fetchTeamById } from "../../Components/apiCalls/team";
import type { Team } from "../../Models/Team";

export function MatchCard({ match }: { match: any }) {
    const [equipes, setEquipes] = useState<Team[]>([]);

    useEffect(() => {
        const loadTeams = async () => {
            const team1 = match.team1Id
                ? await fetchTeamById(match.team1Id).catch(() => ({ nomEquipe: "TBD" }))
                : null;

            const team2 = match.team2Id
                ? await fetchTeamById(match.team2Id).catch(() => ({ nomEquipe: "TBD" }))
                : null;

            setEquipes([team1, team2]);
        };

        loadTeams();
    }, [match.team1Id, match.team2Id]);

    return (
        <div className={styles.matchWrapper}>
            <div className={styles.matchCard}>
                <TeamRow teamName={equipes[0]?.nomEquipe || "TBD"} score={match.score1} />
                <TeamRow teamName={equipes[1]?.nomEquipe || "TBD"} score={match.score2} />
            </div>

            {match.prochainMatchId !== 0 && (
                <svg className={styles.connector}>
                    <path d="M0 20 H30 V60 H60" stroke="black" fill="transparent" />
                </svg>
            )}
        </div>
    );
}