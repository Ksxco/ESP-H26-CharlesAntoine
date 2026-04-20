import type { Bracket } from "../../Models/Bracket";
import { Round } from "./round";

type BracketProps = {
    bracket: Bracket;
};

export default function BracketView({ bracket }: BracketProps) {
    const rounds = bracket?.rounds || [];
    if (!rounds || rounds.length === 0) {
        return <div>Aucun bracket disponible</div>;
    }
    
    return (
        <div>
            {rounds.map((round, index) => (
                <Round key={index} round={round} roundIndex={index} />
            ))}
        </div>
    );
}