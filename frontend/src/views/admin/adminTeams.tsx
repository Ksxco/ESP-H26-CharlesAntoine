import { useEffect, useState } from "react";
import { Button, Card, IconButton } from "@mui/material";
import EditIcon from '@mui/icons-material/Edit';
import DeleteIcon from '@mui/icons-material/Delete';
import { Layout } from "../../layout";
import styles from "../../Components/css/team.module.css";
import { fetchAllTeams } from "../../Components/api/team";
import { ModalComponent } from "../../Components/Modal";
import { AddTeamForm } from "../../Components/Modal/Team/addTeam";
import type { Team } from "../../Models/Team";
import { useSelector } from "react-redux";
import { UpdateTeamForm } from "../../Components/Modal/Team/editTeam";
import { DeleteTeam } from "../../Components/Modal/Team/deleteTeam";

export function AdminTeams() {
    const [loading, setLoading] = useState(true);
    const [teams, setTeams] = useState<Team[]>([]);
    const [open, setOpen] = useState(false);
    const [modalContent, setModalContent] = useState<React.ReactNode>(null);

    const handleOpenAdd = () => {
            setModalContent(<AddTeamForm 
                onClose={() => setOpen(false)}
                onTeamCreated={(createdTeam) => {
                    setTeams(prev => [...prev, createdTeam])
                }}
            />);
            setOpen(true);
        }
    
        function handleOpenUpdate(team: Team) {
            setModalContent(<UpdateTeamForm 
                    team={team}
                    onClose={() => setOpen(false)}
                    onTeamUpdated={(updatedTeam) => {
                        setTeams(prev => prev.map(t => t.id === updatedTeam.id ? updatedTeam : t))
                    }} 
                />)
            setOpen(true);
        }
    
        function handleOpenDelete(team: Team) {
            setModalContent(<DeleteTeam
                team={team}
                onClose={() => setOpen(false)}
                onTeamDeleted={(teamId) => {
                    setTeams(prev => prev.filter(t => t.id !== teamId))
                }} 
            />)
            setOpen(true);
        }

    useEffect(() => {
        fetchAllTeams()
            .then((data: Team[]) => {
                setTeams(data);
                setLoading(false);
            })
            .catch(() => {
                setLoading(false);
            });
    }, []);

    return (
        <Layout>
            <div className={styles.container}>
                <div className={styles.header}>
                    {!useSelector((state: any) => state.user.id) ? (<h1 className={styles.title}>TOUTES LES ÉQUIPES</h1>) : (<h1 className={styles.title}>MES ÉQUIPES</h1>)}
                    <Button variant="contained" color="primary" className={styles.btn} onClick={handleOpenAdd}>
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
                                    <IconButton className={styles.editBtn} onClick={() => handleOpenUpdate(team)}>
                                        <EditIcon />
                                    </IconButton>
                                    <IconButton className={styles.deleteBtn} onClick={() => handleOpenDelete(team)}>
                                        <DeleteIcon />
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