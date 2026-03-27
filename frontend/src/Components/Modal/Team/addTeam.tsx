import { TextField, Button, RadioGroup, FormControlLabel, Radio } from "@mui/material";
import styles from "../../../Components/css/create.module.css";

export function AddTeamForm() {
    return (
        <div className={styles.modalContainer}>
            <h2 className={styles.title}>Ajout d'une équipe</h2>
            <form className={styles.form}>
                {/* Titre */}
                <div className={styles.inputGroup}>
                    <label className={styles.label}>Nom de l'équipe</label>
                    <TextField size="small" fullWidth />
                </div>

                {/* Domaine */}
                <div className={styles.inputGroup}>
                    <label className={styles.label}>Domaine de l'équipe</label>
                    <RadioGroup
                        row
                        name="domaine"
                        className={styles.radioGroup}
                    >
                        <FormControlLabel value="sport" control={<Radio />} label="Sport" />
                        <FormControlLabel value="esport" control={<Radio />} label="Esport" />
                    </RadioGroup>
                </div>

                {/* Insertion de la possibilité de choisir un logo plus tard */}

                {/* Description */}
                <div className={styles.inputGroup}>
                    <label className={styles.label}>Description</label>
                    <textarea className={styles.textarea} />
                </div>

                {/* Bouton */}
                <Button variant="contained" color="primary" fullWidth>
                    Créer le tournoi
                </Button>
            </form>
        </div>
    );
}