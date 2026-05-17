import { TextField, Button, RadioGroup, FormControlLabel, Radio } from "@mui/material";
import styles from "../../../Components/css/create.module.css";
import { useEffect, useState } from "react";
import { useSelector } from "react-redux";
import { fetchAllDomaines } from "../../api/domaine";
import type { Domaine } from "../../../Models/Domaine";
import type { Team } from "../../../Models/Team";
import { createTeam } from "../../api/team";
import { useNotification } from "../../context/NotificationContext";

export function AddTeamForm({ onClose, onTeamCreated } : { onClose: () => void, onTeamCreated: (team: Team) => void }) {
    const [domaine, setDomaine] = useState("");
    const [domaines, setDomaines] = useState<Domaine[]>([]);

    const token = useSelector((state: any) => state.auth.accessToken);
    const userId = useSelector((state: any) => state.auth.user?.id);
    const { show } = useNotification();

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
                const teamData: Team = {
                    id: 0,
                    nomEquipe: formData.get("nomEquipe") as string,
                    description: formData.get("description") as string,
                    logo: "",
                    capitaineId: userId,
                    domaineId: formData.get("domaine") ? parseInt(formData.get("domaine") as string) : 0,
                    listeTournois: [],
                    listeMembres: []
                };
                createTeam(teamData, userId, token).then((result) => {
                    console.log(result)
                    if (result) {
                        onTeamCreated(result);
                        show("L'équipe a été créée avec succès", `success`);
                        onClose();
                    }
                }).catch((error) => {
                    show(error.message, "error");
                });
            }}>
                {/* Titre */}
                <div className={styles.inputGroup}>
                    <TextField label="Nom de l'équipe" required fullWidth name="nomEquipe" />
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
                    <TextField label="Description" name="description" multiline rows={4} />
                </div>

                {/* Bouton */}
                <Button variant="contained" color="primary" fullWidth type="submit">
                    Créer l'équipe
                </Button>
            </form>
        </div>
    );
}