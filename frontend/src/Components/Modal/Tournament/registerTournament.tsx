import { useEffect, useState } from "react";
import { fetchTeamsByUserId } from "../../apiCalls/team";
import { registerTournament } from "../../apiCalls/tournament";
import styles from "../../../Components/css/registerTournament.module.css";
import type { Tournament } from "../../../Models/Tournament";
import type { Team } from "../../../Models/Team";
import { Button } from "@mui/material";

export function RegisterTournament({tournament}: {tournament: Tournament}) {
    const [team, setTeam] = useState<Team[]>([]);
    const [selectedTeam, setSelectedTeam] = useState<number | null>(null);

    const handleInscription = () => {
        registerTournament(tournament ? tournament.id : 0, localStorage.getItem("userId") ? parseInt(localStorage.getItem("userId")!) : 0, team ? (selectedTeam ? selectedTeam : 0) : 0)
        .then((result: any) => {
            if (result) {
                alert("Inscription réussie !");
            }
        })
        .catch((error: any) => {
            throw new Error(error instanceof Error ? error.message : "Erreur lors de l'inscription au tournoi. Veuillez réessayer.");
        });
    }

    useEffect(() => {
        fetchTeamsByUserId(localStorage.getItem("userId") ? parseInt(localStorage.getItem("userId")!) : 0).then((data: Team[]) => {
            if (data.length > 0) {
                setTeam(data);
            }
        });
    }, []);

    return (
        <div className={styles.container}>
            <h2 className={styles.title}>Inscription au tournoi</h2>
            <p>Tournoi : {tournament ? tournament.nom : "Aucun tournoi sélectionné"}</p>
            {tournament.formatId === 1 || tournament.formatId === 9 ?
                <p>Format : 1vs1 / Solo</p>
            :
                <div className={styles.teamSelection}>
                    <p>Format : Équipe</p>
                    <div className={styles.teamList}>
                        <p>Équipes disponibles : </p>
                        <select className={styles.select} value={selectedTeam || ""} onChange={(e) => setSelectedTeam(parseInt(e.target.value))}>
                            <option value="" disabled>Choisissez votre équipe</option>
                            {team.map((t) => (
                                <option key={t.id} value={t.id}>{t.nomEquipe}</option>
                            ))}
                        </select>
                    </div>
                </div>
            }
            <Button variant="contained" color="primary" onClick={handleInscription} disabled={!selectedTeam}>
                S'inscrire
            </Button>
        </div>
    );
}