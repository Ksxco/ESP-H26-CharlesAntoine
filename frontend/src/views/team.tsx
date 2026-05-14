import { useEffect, useState } from "react";
import { Button, Card, IconButton } from "@mui/material";
import EditIcon from '@mui/icons-material/Edit';
import DeleteIcon from '@mui/icons-material/Delete';
import { Layout } from "../layout";
import styles from "../Components/css/team.module.css";
import { fetchAllTeams, fetchTeamsByUserId } from "../Components/api/team";
import { ModalComponent } from "../Components/Modal";
import { AddTeamForm } from "../Components/Modal/Team/addTeam";
import type { Team } from "../Models/Team";
import { MoreVert } from "@mui/icons-material";
import { useNavigate } from "react-router";
import { useSelector } from "react-redux";
import { useNotification } from "../Components/context/NotificationContext";
import type { ApiError } from "../Models/ApiError";

export function Teams() {
    const [loading, setLoading] = useState(true);
    const [teams, setTeams] = useState<Team[]>([]);
    const [open, setOpen] = useState(false);
    const navigate = useNavigate();
    const [modalContent, setModalContent] = useState<React.ReactNode>(null);
    const token = useSelector((state: any) => state.auth.accessToken)
    const userId = useSelector((state: any) => state.auth.user?.id);
    const { show } = useNotification();

    const handleOpen = () => {
        setModalContent(<AddTeamForm onClose={() => setOpen(false)} />);
        setOpen(true);
    }

    useEffect(() => {
        const fetchData = async () => {
            try {
                const data = userId
                    ? await fetchTeamsByUserId(userId, token)
                    : await fetchAllTeams();

                setTeams(data);
            } catch (error) {
                const apiError = error as ApiError;
                console.log(apiError)
                show(apiError.message, "error");
            } finally {
                setLoading(false);
            }
        };

        fetchData();
    }, [userId]);

    return (
        <Layout>
            <div className={styles.container}>
                <div className={styles.header}>
                    {!userId ? (<h1 className={styles.title}>TOUTES LES ÉQUIPES</h1>) : (<h1 className={styles.title}>MES ÉQUIPES</h1>)}
                    <Button variant="contained" color="primary" className={styles.createBtn} onClick={handleOpen}>
                        Créer une équipe
                    </Button>
                </div>
                <div className={styles.teamList}>
                    {loading ? (
                        <p>Chargement des équipes...</p>
                    ) : teams.length === 0 ? (
                        <p>Aucune équipe trouvée.</p>
                    ) : (
                        teams.map((team) => (
                            <Card key={team.id} className={styles.teamCard}>
                                <h2 className={styles.teamName}>{team.nomEquipe}</h2>
                                <div>
                                    {team.capitaineId === userId && (
                                        <>
                                            <IconButton className={styles.editBtn} onClick={() => alert("Page de modification de l'équipe à venir !")}>
                                                <EditIcon />
                                            </IconButton>
                                            <IconButton className={styles.deleteBtn} onClick={() => alert("Page de modification de l'équipe à venir !")}>
                                                <DeleteIcon />
                                            </IconButton>
                                        </>
                                    )}
                                    <IconButton className={styles.membersBtn} onClick={() => navigate(`/teams/${team.id}`)}>
                                        <MoreVert />
                                    </IconButton>
                                </div>
                            </Card>
                        ))
                    )}
                </div>
            </div>
            <ModalComponent open={open} handleClose={() => setOpen(false)} content={modalContent} />
        </Layout>
    );
}