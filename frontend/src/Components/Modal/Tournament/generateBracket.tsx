import { useEffect, useState } from "react";
import { useParams } from "react-router";
import { Button } from "@mui/material";
import styles from "../../../Components/css/tournament.module.css";

import type { Tournament } from "../../../Models/Tournament";
import { fetchTournamentById, generateBracket } from "../../apiCalls/tournament";

export function GenerateBracket({setIsGenerated}: {setIsGenerated: React.Dispatch<React.SetStateAction<boolean>>}) {
    const id = useParams();
    const [tournament, setTournament] = useState<Tournament | null>(null);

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

    const handleGenerate = () => {
        generateBracket(parseInt(id.id!))
            .then(() => {
                alert("Arbre généré avec succès !");
                setIsGenerated(true);
            })
            .catch((error) => {
                alert("Erreur lors de la génération de l'arbre : " + error.message);
            });
    }

    return (
        <div className={styles.container}>
            <h2>Générer l'arbre du tournoi : {tournament ? tournament.nom : "Chargement..."}</h2>
            <p>Êtes-vous sûr de vouloir générer l'arbre pour ce tournoi ? Cette action est irréversible.</p>
            <Button variant="contained" color="primary" onClick={handleGenerate}>
                Générer l'arbre
            </Button>
        </div>
    );
}