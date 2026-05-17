import { useEffect, useState } from "react";
import { Button, IconButton, Tabs, Tab, TextField, Card } from "@mui/material";
import CalendarTodayIcon from '@mui/icons-material/CalendarToday';
import { Layout } from "../../layout";
import styles from "../../Components/css/tournament.module.css";
import { CreateTournamentForm } from "../../Components/Modal/Tournament/addTournament";
import { UpdateTournamentForm } from "../../Components/Modal/Tournament/editTournament";
import { fetchAllTournaments, fetchTournamentById } from "../../Components/api/tournament";
import { ModalComponent } from "../../Components/Modal";
import type { Tournament } from "../../Models/Tournament";
import { Delete, Edit } from "@mui/icons-material";
import { Outlet, useNavigate } from "react-router";
import { DeleteTournament } from "../../Components/Modal/Tournament/deleteTournament";

export function AdminTournaments() {
    const [tab, setTab] = useState(0);
    const [loading, setLoading] = useState(true);
    const [open, setOpen] = useState(false);
    const [modalContent, setModalContent] = useState<React.ReactNode>(null);
    const navigate = useNavigate();

    const [tournaments, setTournaments] = useState<Tournament[]>([]);


    const handleOpenCreate = () => {
        setModalContent(<CreateTournamentForm
            onClose={() => setOpen(false)}
            onTournamentCreated={(createdTournament) => {
                setTournaments(prev => prev.map(t => t.id === createdTournament.id ? createdTournament : t))
            }}
        />);
        setOpen(true);
    }

    async function handleOpenUpdate(id: number) {
        const tournamentData = await fetchTournamentById(id);
        setModalContent(<UpdateTournamentForm
            tournament={tournamentData}
            onClose={() => setOpen(false)}
            onTournamentUpdated={(updatedTournament) => {
                setTournaments(prev => prev.map(t => t.id === updatedTournament.id ? updatedTournament : t))
            }} 
        />);
        setOpen(true);
    }

    async function handleOpenDelete(tournament: Tournament) {
            setModalContent(<DeleteTournament
                tournament={tournament!}
                onClose={() => setOpen(false)}
                onTournamentDeleted={() => {
                    navigate("/tournaments")
                }}
            />)
            setOpen(true);
        }

    useEffect(() => {
        fetchAllTournaments()
            .then((data: Tournament[]) => {
                setTournaments(data);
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
                    <h1 className={styles.title}>GESTION DES TOURNOIS</h1>
                    <Button variant="contained" color="primary" className={styles.btn} onClick={handleOpenCreate}>
                        Créer un tournoi
                    </Button>
                </div>

                <Tabs
                    value={tab}
                    onChange={(_e, v) => setTab(v)}
                    className={styles.tabs}
                >
                    <Tab label="À venir" className={`${styles.tab} ${tab === 0 ? styles.activeTab : ""}`} />
                    <Tab label="Actifs" className={`${styles.tab} ${tab === 1 ? styles.activeTab : ""}`} />
                    <Tab label="Complétés" className={`${styles.tab} ${tab === 2 ? styles.activeTab : ""}`} />
                </Tabs>

                {/* Filtres */}
                <div className={styles.filters}>
                    <div className={styles.dateFilter}>
                    <span>Date de début</span>
                    <TextField size="small" className={styles.input} />
                    <IconButton>
                        <CalendarTodayIcon />
                    </IconButton>
                    </div>
                </div>

                {/* Liste */}
                <div className={styles.list}>
                {loading ? (
                    <p>Chargement des tournois...</p>
                ) : tournaments.length === 0 ? (
                    <p>Aucun tournoi disponible.</p>
                ) : (
                    tournaments.map((t) => (
                    <Card key={t.id} className={styles.card}>
                        <span className={styles.cardText}>
                            {t.nom} - {t.description || "Pas de description"}
                        </span>
                        <div>
                            <IconButton onClick={() => handleOpenUpdate(t.id)}>
                                <Edit />
                            </IconButton>
                            <IconButton onClick={() => handleOpenDelete(t)}>
                                <Delete />
                            </IconButton>
                        </div>
                    </Card>
                    ))
                )}
                </div>
                <Outlet />
            </div>
            <ModalComponent open={open} handleClose={() => setOpen(false)} content={modalContent} />
        </Layout>
  );
}