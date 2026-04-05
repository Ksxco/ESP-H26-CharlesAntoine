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

export function InfoTournament() {
    const id = useParams();
    const [tournament, setTournament] = useState<Tournament | null>(null);
    const [discipline, setDiscipline] = useState<string>("");
    const [domaine, setDomaine] = useState<string>("");
    const [etat, setEtat] = useState<string>("");
    const [format, setFormat] = useState<string>("");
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
            fetchDisciplineById(parseInt(id.id)).then((data: Discipline) => { setDiscipline(data ? data.discipline : "Discipline inconnue"); });
            fetchDomaineById(parseInt(id.id)).then((data: Domaine) => { setDomaine(data ? data.domaine : "Domaine inconnu"); });
            fetchEtatById(parseInt(id.id)).then((data: Etat) => { setEtat(data ? data.etat : "État inconnu"); });
            fetchFormatById(parseInt(id.id)).then((data: Format) => { setFormat(data ? data.format : "Format inconnu"); });
            console.log([discipline, domaine, etat, format]);
            fetchTournamentById(parseInt(id.id))
                .then((data: Tournament) => {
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
        <> 
            <Card className={styles.tournamentDetails}>
                {tournament ? (
                    <div>
                        <h2>{tournament.nom}</h2>
                        <p>{tournament.description}</p>
                        <p>Discipline : {discipline}</p>
                        <p>Domaine : {domaine}</p>
                        <p>État : {etat}</p>
                        <p>Format : {format}</p>
                        <p>Dates : {new Date(tournament.dateDebutTournoi).toLocaleDateString()} - {new Date(tournament.dateFinTournoi).toLocaleDateString()}</p>
                        <Button variant="contained" color="primary" onClick={handleOpen}>
                            S'inscrire
                        </Button>

                    </div>
                ) : (
                    <p>Chargement des détails du tournoi...</p>
                )}
            </Card>
            <ModalComponent open={open} handleClose={() => setOpen(false)} content={modalContent} />
        </>    
    );
}