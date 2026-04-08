import { useEffect, useState } from "react";
import { fetchTeamsByTournamentId, fetchTeamsByUserId } from "../../apiCalls/team";
import { registerTournament } from "../../apiCalls/tournament";
import styles from "../../../Components/css/registerTournament.module.css";
import type { Tournament } from "../../../Models/Tournament";
import type { Team } from "../../../Models/Team";
import { Button } from "@mui/material";

export function RegisterTournament({tournament}: {tournament: Tournament}) {
    const [team, setTeam] = useState<Team[]>([]);
    const [listRegistration, setListRegistration] = useState<string[]>([]);
    const [selectedTeam, setSelectedTeam] = useState<number | null>(null);

    const handleInscription = () => {
        registerTournament(tournament ? tournament.id : 0, localStorage.getItem("userId") ? parseInt(localStorage.getItem("userId")!) : 0, team ? (selectedTeam ? selectedTeam : 0) : 0)
        .then((result) => {
            if (result) {
                window.location.reload();
            }
        })
        .catch((error) => {
            console.error(error instanceof Error ? error.message : "Erreur lors de l'inscription au tournoi. Veuillez réessayer.");
        });
    }

    useEffect(() => {
        fetchTeamsByUserId(localStorage.getItem("userId") ? parseInt(localStorage.getItem("userId")!) : 0).then((data: Team[]) => {
            if (data.length > 0) {
                setTeam(data);
            }
        });
        fetchTeamsByTournamentId(tournament ? tournament.id : 0).then((data: Team[]) => {
            if (data.length > 0) {
                const registeredTeams = data.map((t) => t.nomEquipe);
                setListRegistration(registeredTeams);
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
                            {team.length > 0 && listRegistration.length > 0 ? (
                                team.map((t) => {
                                    if (!listRegistration.includes(t.nomEquipe)) {
                                        return <option key={t.id} value={t.id}>{t.nomEquipe}</option>
                                    }
                                })
                            ) : (
                                <option value="" disabled>Aucune équipe disponible</option>
                            )}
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