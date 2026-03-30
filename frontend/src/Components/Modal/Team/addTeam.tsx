import { TextField, Button, RadioGroup, FormControlLabel, Radio } from "@mui/material";
import styles from "../../../Components/css/create.module.css";
import { useEffect, useState } from "react";
import { fetchAllDomaines } from "../../apiCalls/domaine";
import type { Domaine } from "../../../Models/Domaine";
import type { Team } from "../../../Models/Team";
import { createTeam } from "../../apiCalls/team";

export function AddTeamForm() {
    const [domaine, setDomaine] = useState("");
    const [domaines, setDomaines] = useState<Domaine[]>([]);

    const handleDomaineChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        setDomaine((event.target as HTMLInputElement).value);
    };

    useEffect(() => {
        fetchAllDomaines().then((data: Domaine[]) => { setDomaines(data); });
    }, []);

    return (
        <div className={styles.modalContainer}>
            <h2 className={styles.title}>Ajout d'une équipe</h2>
            <form className={styles.form} onSubmit={(e) => {
                e.preventDefault();
                const formData = new FormData(e.currentTarget);
                const teamData = {
                    id: 0, // L'ID sera généré par le backend
                    nomEquipe: formData.get("teamName") as string,
                    description: formData.get("description") as string,
                    logo: "", // À gérer plus tard
                    capitaineId: localStorage.getItem("userId") ? parseInt(localStorage.getItem("userId")!) : 0,
                    domaineId: formData.get("domaine") ? parseInt(formData.get("domaine") as string) : 0
                };
                console.log("Team data to create:", teamData); // Log des données de l'équipe à créer
                createTeam(teamData as Team).then((result) => {
                    if (result) {
                        window.location.reload();
                    } else {
                        alert("Erreur lors de la création de l'équipe. Veuillez réessayer.");
                    }
                });
            }}>
                {/* Titre */}
                <div className={styles.inputGroup}>
                    <label className={styles.label}>Nom de l'équipe</label>
                    <TextField size="small" fullWidth name="teamName" />
                </div>

                {/* Domaine */}
                <div className={styles.inputGroup}>
                    <label className={styles.label}>Domaine de l'équipe</label>
                    <RadioGroup
                        row
                        name="domaine"
                        className={styles.radioGroup}
                        value={domaine}
                        onChange={handleDomaineChange}
                    >
                        {domaines.map((d) => (
                            <FormControlLabel
                                key={d.id}
                                value={d.id}
                                control={<Radio />}
                                label={d.domaine}
                            />
                        ))}

                    </RadioGroup>
                </div>

                {/* Insertion de la possibilité de choisir un logo plus tard */}

                {/* Description */}
                <div className={styles.inputGroup}>
                    <label className={styles.label}>Description</label>
                    <textarea className={styles.textarea} name="description" />
                </div>

                {/* Bouton */}
                <Button variant="contained" color="primary" fullWidth type="submit">
                    Créer l'équipe
                </Button>
            </form>
        </div>
    );
}