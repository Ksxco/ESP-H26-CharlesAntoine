import type { Bracket } from "../../Models/Bracket";
import { Round } from "./round";
import styles from "../../Components/css/bracket.module.css";
import { BracketLines } from "./addon/bracketLine";
import { useRef } from "react";

type BracketProps = {
    bracket: Bracket;
};

export default function BracketView({ bracket }: BracketProps) {
    const rounds = bracket.rounds;
    if (!rounds || rounds.length === 0) {
        return <div>Aucun bracket disponible</div>;
    }

    const containerRef = useRef<HTMLDivElement>(null);
    const matchRefs = useRef<any[][]>([]);

    const registerMatchRef = (roundIndex: number, matchIndex: number, el: any) => {
        if (!matchRefs.current[roundIndex]) {
            matchRefs.current[roundIndex] = [];
        }
        matchRefs.current[roundIndex][matchIndex] = el;
    };

    return (
        <div ref={containerRef} className={styles.bracketContainer}>
            {rounds.map((round, index) => (
                <div key={index} className={styles.roundWrapper}>
                    <Round round={round} roundIndex={index} registerMatchRef={registerMatchRef} />
                    <BracketLines containerRef={containerRef} matchRefs={matchRefs} />
                </div>
            ))}
        </div>
    );
}