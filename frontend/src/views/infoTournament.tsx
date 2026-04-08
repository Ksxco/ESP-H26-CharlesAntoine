import { useParams } from "react-router";
import { useEffect, useState } from "react";
import { Button, Card } from "@mui/material";
import styles from "../Components/css/tournament.module.css";

import type { Discipline } from "../Models/Discipline";
import type { Domaine } from "../Models/Domaine";
import type { Etat } from "../Models/Etat";
import type { Format } from "../Models/Format";
import type { Tournament } from "../Models/Tournament";

import { fetchDisciplineById } from "../Components/apiCalls/discipline";
import { fetchDomaineById } from "../Components/apiCalls/domaine";
import { fetchEtatById } from "../Components/apiCalls/etat";
import { fetchFormatById } from "../Components/apiCalls/format";
import { fetchTournamentById } from "../Components/apiCalls/tournament";

import { ModalComponent } from "../Components/Modal";
import { RegisterTournament } from "../Components/Modal/Tournament/registerTournament";
import { Layout } from "../layout";
import { fetchTeamsByTournamentId } from "../Components/apiCalls/team";
import type { Team } from "../Models/Team";

export function InfoTournament() {
    const id = useParams();
    const [tournament, setTournament] = useState<Tournament | null>(null);
    const [discipline, setDiscipline] = useState<string>("");
    const [domaine, setDomaine] = useState<string>("");
    const [etat, setEtat] = useState<string>("");
    const [format, setFormat] = useState<string>("");
    const [listRegistration, setListRegistration] = useState<string[]>([]);
    const [modalContent, setModalContent] = useState<React.ReactNode>(null);
    const [open, setOpen] = useState(false);

    const handleOpen = () => {
        if (tournament) {
            setModalContent(<RegisterTournament tournament={tournament} />);
            setOpen(true);
        }
    }

    useEffect(() => {
        if (id.id) {
            fetchTournamentById(parseInt(id.id))
                .then((data: Tournament) => {
                    fetchDisciplineById(parseInt(data.disciplineId.toString())).then((data: Discipline) => { setDiscipline(data ? data.discipline : "Discipline inconnue"); });
                    fetchDomaineById(parseInt(data.domaineId.toString())).then((data: Domaine) => { setDomaine(data ? data.domaine : "Domaine inconnu"); });
                    fetchEtatById(parseInt(data.etatId.toString())).then((data: Etat) => { setEtat(data ? data.etat : "État inconnu"); });
                    fetchFormatById(parseInt(data.formatId.toString())).then((data: Format) => { setFormat(data ? data.format : "Format inconnu"); });
                    fetchTeamsByTournamentId(parseInt(data.id.toString())).then((data: Team[]) => {
                        if (data.length > 0) {
                            const inscriptions = data.map((team) => team.nomEquipe);
                            setListRegistration(inscriptions);
                        }
                    });
                    setTournament(data);
                })
                .catch((error) => {
                    console.error("Erreur lors de la récupération du tournoi :", error);
                });
        }
        else {
            throw new Error("ID du tournoi manquant dans l'URL.");
        }
    }, [id]);

    return (
        <Layout>
            <div className={styles.container}>
                {tournament ? (
                    <div className={styles.infoContainer}>
                        <div>
                            <h1 className={styles.title}>{tournament.nom}</h1>
                            <p><strong>Discipline :</strong> {discipline}</p>
                            <p><strong>Domaine :</strong> {domaine}</p>
                            <p><strong>État :</strong> {etat}</p>
                            <p><strong>Format :</strong> {format}</p>
                            <p><strong>Date de début :</strong> {new Date(tournament.dateDebutTournoi).toLocaleDateString()}</p>
                            <p><strong>Date de fin :</strong> {new Date(tournament.dateFinTournoi).toLocaleDateString()}</p>
                            <Button variant="contained" color="primary" onClick={handleOpen} disabled={localStorage.getItem("userId") ? false : true}>
                                S'inscrire au tournoi
                            </Button>
                            {!localStorage.getItem("userId") && <p className={styles.error}>Veuillez vous connecter pour vous inscrire à ce tournoi.</p>}
                        </div>
                        <div className={styles.listRegistration}>
                            <h2 className={styles.subtitle}>Inscriptions</h2>
                            <p>Nombre d'inscriptions : {listRegistration.length}</p>
                            {listRegistration.length > 0 ? (
                                <Card className={styles.registrationCard}>
                                    <ul>
                                        {listRegistration.map((inscription, index) => (
                                            <li key={index}>{inscription}</li>
                                        ))}
                                    </ul>
                                </Card>
                            ) : (
                                <p>Aucune inscription pour le moment.</p>
                            )}
                        </div>
                    </div>
                ) : (
                    <p>Tournoi non trouvé.</p>
                )}
            </div>
            <ModalComponent open={open} handleClose={() => setOpen(false)} content={modalContent} />
        </Layout>
    );
}