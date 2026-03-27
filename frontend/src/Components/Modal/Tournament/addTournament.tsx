import {
  TextField,
  FormControlLabel,
  Button,
  RadioGroup,
  Radio
} from "@mui/material";
import styles from "../../../Components/css/create.module.css";

export function CreateTournamentForm() {

    return (
        <div className={styles.modalContainer}>
            <h2 className={styles.title}>Ajout d'un tournoi</h2>
            <form className={styles.form}>
                {/* Titre */}
                <div className={styles.inputGroup}>
                    <label className={styles.label}>Nom</label>
                    <TextField size="small" fullWidth />
                </div>

                {/* Dates tournoi */}
                <div className={styles.row}>
                    <TextField label="Date début tournoi" type="date" size="small" InputLabelProps={{ shrink: true }} fullWidth />
                    <TextField label="Date fin tournoi" type="date" size="small" InputLabelProps={{ shrink: true }} fullWidth />
                </div>

                {/* Dates inscription */}
                <div className={styles.row}>
                    <TextField label="Début inscription" type="date" size="small" InputLabelProps={{ shrink: true }} fullWidth />
                    <TextField label="Fin inscription" type="date" size="small" InputLabelProps={{ shrink: true }} fullWidth />
                </div>

                {/* Domaine */}
                <div className={styles.inputGroup}>
                    <label className={styles.label}>Domaine du tournoi</label>
                    <RadioGroup
                        row
                        name="domaine"
                        className={styles.radioGroup}
                    >
                        <FormControlLabel value="sport" control={<Radio />} label="Sport" />
                        <FormControlLabel value="esport" control={<Radio />} label="Esport" />
                    </RadioGroup>
                </div>

                {/* Discipline */}
                <select className={styles.select}>
                    <option>Liste des sports/jeux vidéo</option>
                </select>

                {/* Équipe */}
                <select className={styles.select}>
                    <option>Liste des équipes</option>
                </select>

                {/* Format */}
                <select className={styles.select}>
                    <option>1v1</option>
                    <option>2v2</option>
                    <option>3v3</option>
                    <option>4v4</option>
                    <option>5v5</option>
                    <option>6v6</option>
                </select>

                {/* Prix */}
                <div className={styles.inputGroup}>
                    <label className={styles.label}>Prix</label>
                    <TextField size="small" type="number" />
                </div>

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