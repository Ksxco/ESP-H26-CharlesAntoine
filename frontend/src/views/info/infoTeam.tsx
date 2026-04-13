import { useParams } from "react-router"
import { useEffect, useState } from "react";
import styles from "../../Components/css/team.module.css";
import { fetchTeamById } from "../../Components/apiCalls/team";
import type { Team } from "../../Models/Team";
import { Layout } from "../../layout";

export function InfoTeam() {
    const id = useParams();
    const [team, setTeam] = useState<Team | null>(null);

    useEffect(() => {
        if (id.id) {
            fetchTeamById(parseInt(id.id))
                .then((data: Team) => {
                    console.log(data);
                    setTeam(data);
                })
                .catch((error) => {
                    console.error("Erreur lors de la récupération de l'équipe :", error);
                });
        }
        else {
            throw new Error("ID de l'équipe manquant dans l'URL.");
        }
    }, [id.id]);

    return (
        <Layout>
            <div className={styles.container}>
                <h1 className={styles.title}>{team ? team.nomEquipe : "Équipe non trouvée"}</h1>
                <p>ID de l'équipe : {id.id}</p>
                <p>Description de l'équipe : {team ? team.description : "Aucune description disponible"}</p>
            </div>
        </Layout>
    )
}