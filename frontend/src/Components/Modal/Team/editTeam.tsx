import { TextField, Button, RadioGroup, FormControlLabel, Radio } from "@mui/material";
import styles from "../../../Components/css/create.module.css";
import { useEffect, useState } from "react";
import { useSelector } from "react-redux";
import { fetchAllDomaines } from "../../api/domaine";
import type { Domaine } from "../../../Models/Domaine";
import type { Team } from "../../../Models/Team";
import { updateTeam } from "../../api/team";
import { useNotification } from "../../context/NotificationContext";

export function UpdateTeamForm({ team, onClose, onTeamUpdated } : { team: Team, onClose: () => void, onTeamUpdated: (team: Team) => void }) {
    const token = useSelector((state: any) => state.auth.accessToken);
    const { show } = useNotification();

    const [formData, setFormData] = useState({
        nomEquipe: team.nomEquipe,
        description: team.description,
        domaineId: team.domaineId
    })

    const [selectedDomaine, setSelectedDomaine] = useState<number>(team.domaineId);
    const [domaines, setDomaines] = useState<Domaine[]>([]);

    const handleDomaineChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        setSelectedDomaine(parseInt(event.target.value));
    };

    const handleInputChange = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement | HTMLSelectElement>) => {
        const { name, value } = e.target;

        setFormData((prev) => ({
            ...prev,
            [name]:
                name === "domaine"
                ? Number(value)
                : value
        }));
    }

    useEffect(() => {
        fetchAllDomaines().then((data: Domaine[]) => { setDomaines(data); });
    }, []);

    return (
        <div className={styles.modalContainer}>
            <h2 className={styles.title}>Modification d'une équipe</h2>
            <form className={styles.form} onSubmit={async (e) => {
                e.preventDefault();
                const teamData: Team ={
                    ...team,
                    nomEquipe: formData.nomEquipe,
                    description: formData.description,
                    domaineId: selectedDomaine
                };
                
                try{
                    const result = await updateTeam(teamData, token);
                    if(result) {
                        onTeamUpdated(result);
                        show("Équipe modifiée avec succès", `success`);
                        onClose();
                    }
                } catch (error: any) {
                    show(error.message, "error");
                }
            }}>
                {/* Titre */}
                <div className={styles.inputGroup}>
                    <TextField fullWidth label="Nom de l'équipe" name="teamName" value={formData.nomEquipe} onChange={handleInputChange} />
                </div>

                {/* Domaine */}
                <div className={styles.inputGroup}>
                    <label className={styles.label}>Domaine de l'équipe</label>
                    <RadioGroup
                        row
                        name="domaine"
                        className={styles.radioGroup}
                        value={selectedDomaine}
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
                    <TextField label="Description" name="description" multiline value={formData.description} onChange={handleInputChange} rows={4} />
                </div>

                {/* Bouton */}
                <Button variant="contained" color="primary" fullWidth type="submit">
                    Modifier l'équipe
                </Button>
            </form>
        </div>
    );
}