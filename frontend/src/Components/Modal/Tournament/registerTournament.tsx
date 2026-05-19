import { useEffect, useState } from "react";
import { fetchTeamsByTournamentId, fetchTeamsByUserId } from "../../api/team";
import { registerTournament } from "../../api/tournament";
import styles from "../../../Components/css/registerTournament.module.css";
import type { Tournament } from "../../../Models/Tournament";
import type { Team } from "../../../Models/Team";
import { Button } from "@mui/material";
import { useSelector } from "react-redux";
import { useNotification } from "../../context/NotificationContext";

export function RegisterTournament({tournament}: {tournament: Tournament}) {
    const token = useSelector((state: any) => state.auth.accessToken);
    const userId = useSelector((state: any) => state.auth.user?.id);
    const { show } = useNotification();
    const [team, setTeam] = useState<Team[]>([]);
    const [listRegistration, setListRegistration] = useState<string[]>([]);
    const [selectedTeam, setSelectedTeam] = useState<number | null>(null);

    const handleInscription = () => {
        registerTournament(tournament ? tournament.id : 0, userId, team ? (selectedTeam ? selectedTeam : 0) : 0, token)
        .then((result) => {
            if (result) {
                window.location.reload();
            }
        })
        .catch((error) => {
            show(error.message, "error");
        });
    }

    useEffect(() => { 
        fetchTeamsByUserId(userId, token).then((data: Team[]) => {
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