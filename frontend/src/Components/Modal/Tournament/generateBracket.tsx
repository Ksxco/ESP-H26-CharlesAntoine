import { useEffect, useState } from "react";
import { useParams } from "react-router";
import { Button } from "@mui/material";
import styles from "../../../Components/css/bracket.module.css";
import type { Tournament } from "../../../Models/Tournament";

import { fetchTournamentById, generateBracket } from "../../apiCalls/tournament";
import { mapBracket } from "../../mapper/bracketMapper";

export function GenerateBracket() {
    const id = useParams();
    const [tournament, setTournament] = useState<Tournament | null>(null);
    const [selectedType, setSelectedType] = useState<string>("");

    useEffect(() => {
        if (id.id) {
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

    const handleGenerate = async () => {
        try{
            const bracket = await generateBracket(parseInt(id.id!), selectedType);
            const updatedTournament = await fetchTournamentById(parseInt(id.id!));
            setTournament({...updatedTournament, bracket: bracket});
            //window.location.reload();
        }
        catch (error) {
            console.error("Erreur lors de la génération de l'arbre :", error);
        }
    }

    return (
        <div className={styles.modalContainer}>
            <h2>Générer l'arbre du tournoi : {tournament ? tournament.nom : "Chargement..."}</h2>
            <div className={styles.content}>
                <select className={styles.select} value={selectedType} onChange={(e) => setSelectedType(e.target.value)}>
                    <option value="">Sélectionnez le type de bracket</option>
                    <option value="single">Simple élimination</option>
                    <option value="double" disabled>Double élimination (non disponible)</option>
                </select>
                <Button className={styles.button} variant="contained" color="primary" onClick={handleGenerate}>
                    Générer l'arbre
                </Button>
            </div>
            <p className={styles.warningText}>Attention : Cette action est irréversible. Assurez-vous que tous les participants sont correctement inscrits avant de générer l'arbre.</p>
        </div>
    );
}