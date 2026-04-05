import { useEffect, useState } from "react";
import { fetchTeamsByUserId } from "../../apiCalls/team";
import { registerTournament } from "../../apiCalls/tournament";
import styles from "../../../Components/css/registerTournament.module.css";
import type { Tournament } from "../../../Models/Tournament";
import type { Team } from "../../../Models/Team";
import { Button } from "@mui/material";

export function RegisterTournament({tournament}: {tournament: Tournament}) {
    const [team, setTeam] = useState<Team | null>(null);
    const [selectedTeam, setSelectedTeam] = useState<number | null>(null);

    const handleInscription = () => {
        registerTournament(tournament ? tournament.id : 0, localStorage.getItem("userId") ? parseInt(localStorage.getItem("userId")!) : 0, team ? team.id : 0)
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
            console.log("Équipes récupérées pour l'utilisateur :", data);
            if (data.length > 0) {
                setTeam(data[0]);
            }
        });
    }, []);

    console.log("Tournoi reçu dans le modal d'inscription :", tournament);

    return (
        <div className={styles.container}>
            <h2 className={styles.title}>Inscription au tournoi</h2>
            <p>Tournoi : {tournament ? tournament.nom : "Aucun tournoi sélectionné"}</p>
            {tournament.formatId === 1 || tournament.formatId === 9 ?
                <p>Format : 1vs1 / Solo</p>
            :
                <>
                    <p>Format : Équipe</p>
                    <select className={styles.select} value={selectedTeam || ""} onChange={(e) => setSelectedTeam(parseInt(e.target.value))}>
                        <option value="" disabled>Choisissez votre équipe</option>
                        {team ? <option value={team.id}>{team.nomEquipe}</option> : <option value="">Aucune équipe disponible</option>}
                    </select>
                </> 
            }
            <Button variant="contained" color="primary" className={styles.registerBtn} onClick={handleInscription} disabled={tournament.formatId !== 1 && tournament.formatId !== 9 && !selectedTeam}>
                S'inscrire
            </Button>
        </div>
    );
}