import { useEffect, useState } from "react";
import { Button, IconButton } from "@mui/material";
import EditIcon from '@mui/icons-material/Edit';
import PersonIcon from '@mui/icons-material/Person';
import { Layout } from "../layout";
import styles from "../Components/css/team.module.css";
import { fetchAllTeams, fetchTeamsByUserId } from "../Components/apiCalls/team";
import { ModalComponent } from "../Components/Modal";
import { AddTeamForm } from "../Components/Modal/Team/addTeam";
import type { Team } from "../Models/Team";

export function Teams() {
    const [loading, setLoading] = useState(true);
    const [teams, setTeams] = useState<Team[]>([]);
    const [open, setOpen] = useState(false);
    const [modalContent, setModalContent] = useState<React.ReactNode>(null);

    const handleOpen = () => {
        setModalContent(<AddTeamForm />);
        setOpen(true);
    }

    useEffect(() => {
        if (!localStorage.getItem("userId")) {
            fetchAllTeams()
                .then((data: Team[]) => {
                    setTeams(data);
                    setLoading(false);
                    console.log("Fetched teams:", data);
                })
                .catch((error) => {
                    console.error("Error fetching teams:", error);
                    setLoading(false);
                });
        }
        else {
            fetchTeamsByUserId(localStorage.getItem("userId") ? parseInt(localStorage.getItem("userId")!) : 0)
            .then((data: Team[]) => {
                setTeams(data);
                setLoading(false);
                console.log("Fetched teams:", data);
            })
            .catch((error) => {
                console.error("Error fetching teams:", error);
                setLoading(false);
            });
        }
    }, []);

    return (
        <Layout>
            <div className={styles.container}>
                <div className={styles.header}>
                    {!localStorage.getItem("userId") ? 
                        <h1 className={styles.title}>TOUTES LES ÉQUIPES</h1> 
                    : 
                        <h1 className={styles.title}>VOS ÉQUIPES</h1>
                    }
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
                            <div key={team.id} className={styles.teamCard}>
                                <h2 className={styles.teamName}>{team.nomEquipe}</h2>
                                <div className={styles.teamActions}>
                                    <IconButton color="primary">
                                        <EditIcon />
                                    </IconButton>
                                    <IconButton color="primary">
                                        <PersonIcon />
                                    </IconButton>
                                </div>
                            </div>
                        ))
                    )}
                </div>
            </div>
            <ModalComponent open={open} handleClose={() => setOpen(false)} content={modalContent} />
        </Layout>
    );
}