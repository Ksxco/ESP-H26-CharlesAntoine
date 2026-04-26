import { useEffect, useState } from "react";
import styles from "../../Components/css/bracket.module.css";
import { TeamRow } from "./teamRow";
import { fetchTeamById } from "../../Components/apiCalls/team";
import type { Team } from "../../Models/Team";

export function MatchCard({ match, innerRef }: { match: any; innerRef: any }) {
    const [equipes, setEquipes] = useState<Team[]>([]);

    useEffect(() => {
        const loadTeams = async () => {
            const team1 = match.equipe1Id
                ? await fetchTeamById(match.equipe1Id).catch(() => ({ nomEquipe: "TBD" }))
                : null;

            const team2 = match.equipe2Id
                ? await fetchTeamById(match.equipe2Id).catch(() => ({ nomEquipe: "TBD" }))
                : null;

            setEquipes([team1, team2]);
        };

        loadTeams();
    }, [match.equipe1Id, match.equipe2Id]);

    return (
        <div ref={innerRef} className={styles.matchWrapper}>
            <div className={styles.matchCard}>
                <TeamRow teamName={equipes[0]?.nomEquipe || "TBD"} score={match.scoreEquipe1} />
                <TeamRow teamName={equipes[1]?.nomEquipe || "TBD"} score={match.scoreEquipe2} />
            </div>

            {match.prochainMatchId !== 0 && (
                <svg className={styles.connector}>
                    <path d="M0 20 H30 V60 H60" stroke="black" fill="transparent" />
                </svg>
            )}
        </div>
    );
}