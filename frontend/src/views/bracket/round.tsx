import { Card } from "@mui/material";
import styles from "../../Components/css/bracket.module.css";
import { MatchCard } from "./matchCard";

export function Round({ round, roundIndex }: { round: any; roundIndex: number }) {
    const spacing = Math.pow(2, roundIndex) * 20;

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
                    <MatchCard match={match} />
                </Card>
            ))}
        </div>
    );
}