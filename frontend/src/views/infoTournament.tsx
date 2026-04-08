import { useParams } from "react-router";
import { useEffect, useState } from "react";
import { Button } from "@mui/material";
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
            fetchTournamentById(parseInt(id.id))
                .then((data: Tournament) => {
                    fetchDisciplineById(parseInt(data.disciplineId.toString())).then((data: Discipline) => { setDiscipline(data ? data.discipline : "Discipline inconnue"); });
                    fetchDomaineById(parseInt(data.domaineId.toString())).then((data: Domaine) => { setDomaine(data ? data.domaine : "Domaine inconnu"); });
                    fetchEtatById(parseInt(data.etatId.toString())).then((data: Etat) => { setEtat(data ? data.etat : "État inconnu"); });
                    fetchFormatById(parseInt(data.formatId.toString())).then((data: Format) => { setFormat(data ? data.format : "Format inconnu"); });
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
            <div className={styles.infoContainer}>
                <h1 className={styles.infoTitle}>{tournament ? tournament.nom : "Tournoi non trouvé"}</h1>
                <p><strong>Description :</strong> {tournament ? tournament.description : "Aucune description disponible"}</p>
                <p><strong>Discipline :</strong> {discipline}</p>
                <p><strong>Domaine :</strong> {domaine}</p>
                <p><strong>Format :</strong> {format}</p>
                <p><strong>État :</strong> {etat}</p>
                <Button variant="contained" color="primary" onClick={handleOpen} disabled={!tournament || etat !== "Inscription ouverte"}>
                    S'inscrire
                </Button>
            </div>
            <ModalComponent open={open} handleClose={() => setOpen(false)} content={modalContent} />
        </Layout>
    );
}