import { useEffect, useState } from "react";
import { Button, IconButton, Tabs, Tab, TextField } from "@mui/material";
import CalendarTodayIcon from '@mui/icons-material/CalendarToday';
import EditIcon from '@mui/icons-material/Edit';
import PersonIcon from '@mui/icons-material/Person';
import { Layout } from "../layout";
import styles from "../Components/css/tournament.module.css";
import { CreateTournamentForm } from "../Components/Modal/Tournament/addTournament";
import { fetchAllTournaments } from "../Components/apiCalls/tournament";
import { ModalComponent } from "../Components/Modal";
import type { Tournament } from "../Models/Tournament";

export function Tournaments() {
    const [tab, setTab] = useState(0);
    const [loading, setLoading] = useState(true);
    const [tournaments, setTournaments] = useState<Tournament[]>([]);
    const [open, setOpen] = useState(false);
    const [modalContent, setModalContent] = useState<React.ReactNode>(null);

    const handleOpen = () => {
        setModalContent(<CreateTournamentForm />);
        setOpen(true);
    }

    useEffect(() => {
        fetchAllTournaments()
            .then((data: Tournament[]) => {
                setTournaments(data);
                setLoading(false);
                console.log("Fetched tournaments:", data);
            })
            .catch((error) => {
                console.error("Error fetching tournaments:", error);
                setLoading(false);
            });
    }, []);

    return (
        <Layout>
            <div className={styles.container}>
                <div className={styles.header}>
                    <h1 className={styles.title}>TOURNOIS</h1>
                    <Button variant="contained" color="primary" className={styles.createBtn} onClick={handleOpen}>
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
                    <div key={t.id} className={styles.card}>
                        <span className={styles.cardText}>
                            {t.nom} - {t.description || "Pas de description"}
                        </span>

                        <div>
                            <IconButton>
                                <EditIcon />
                            </IconButton>
                            <IconButton>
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