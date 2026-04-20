import styles from "../../Components/css/bracket.module.css";

export function TeamRow({ teamName, score }: { teamName: string; score: number; }) {
    return (
        <div className={styles.teamRow}>
            <span className={styles.teamName}>{teamName}</span>
            <span className={styles.score}>{score ?? "-"}</span>
        </div>
    );
}