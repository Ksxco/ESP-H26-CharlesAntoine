import { Card } from "@mui/material";
import styles from "../../Components/css/bracket.module.css";
import { MatchCard } from "./matchCard";

export function Round({ round, roundIndex, registerMatchRef }: { round: any; roundIndex: number; registerMatchRef: (roundIndex: number, matchIndex: number, el: any) => void }) {
    const spacing = Math.pow(2, roundIndex) * 60;

    return (
        <div className={styles.round}>
            <h3 className={styles.roundTitle}>{round.nom}</h3>
            {round.matches.map((match: any, index: number) => (
                <Card
                    key={index}
                    className={styles.matchContainer}
                    style={{
                        marginTop: index === 0 ? spacing : spacing * 2
                    }}
                >
                    <MatchCard
                    key={index}
                    match={match}
                    innerRef={(el: any) => registerMatchRef(roundIndex, index, el)}
                />
                </Card>
            ))}
        </div>
    );
}