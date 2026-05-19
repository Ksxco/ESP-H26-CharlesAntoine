import { useEffect, useState } from "react";
import styles from "../../../Components/css/bracket.module.css";

type Props = {
    matchRefs: any;
    containerRef: React.RefObject<HTMLDivElement | null>;
};

export function BracketLines({ matchRefs, containerRef }: Props) {
    const [lines, setLines] = useState<any[]>([]);

    useEffect(() => {
        if (!containerRef || !containerRef.current) return;

        const containerRect = containerRef.current.getBoundingClientRect();
        const newLines: any[] = [];

        matchRefs.current.forEach((round: any[], rIndex: number) => {
            if (!matchRefs.current[rIndex + 1]) return;

            round.forEach((matchEl: any, mIndex: number) => {
                const nextMatch =
                    matchRefs.current[rIndex + 1][Math.floor(mIndex / 2)];

                if (!matchEl || !nextMatch) return;

                const rect1 = matchEl.getBoundingClientRect();
                const rect2 = nextMatch.getBoundingClientRect();

                const x1 = rect1.right - containerRect.left;
                const y1 = rect1.top + rect1.height / 2 - containerRect.top;

                const x2 = rect2.left - containerRect.left;
                const y2 = rect2.top + rect2.height / 2 - containerRect.top;

                newLines.push({ x1, y1, x2, y2 });
            });
        });

        setLines(newLines);
    }, [matchRefs, containerRef]);

    return (
        <svg className={styles.globalLines}>
            {lines.map((l, i) => (
                <path
                    key={i}
                    d={`
                        M ${l.x1} ${l.y1}
                        H ${l.x1 + 40}
                        V ${l.y2}
                        H ${l.x2}
                    `}
                    className={styles.line}
                />
            ))}
        </svg>
    );
}