import {
  TextField,
  FormControlLabel,
  Button,
  RadioGroup,
  Radio
} from "@mui/material";
import styles from "../../../Components/css/create.module.css";
import { useEffect, useState } from "react";
import { useSelector } from "react-redux";
import { fetchAllDisciplines } from "../../api/discipline";
import { fetchAllFormats } from "../../api/format";
import { fetchAllDomaines } from "../../api/domaine";
import type { Discipline } from "../../../Models/Discipline";
import type { Format } from "../../../Models/Format";
import type { Domaine } from "../../../Models/Domaine";
import { updateTournament } from "../../api/tournament";
import type { Tournament } from "../../../Models/Tournament";
import { useNotification } from "../../context/NotificationContext";

export function UpdateTournamentForm({ tournament, onClose } : { tournament: Tournament, onClose: () => void }) {
    const token = useSelector((state: any) => state.auth.accessToken);
    const userId = useSelector((state: any) => state.auth.user?.id);
    const { show } = useNotification();

    const [formData, setFormData] = useState({
        nom: tournament.nom,
        cashPrize: tournament.cashPrize,
        description: tournament.description ?? "",
        disciplineId: tournament.disciplineId,
        formatId: tournament.formatId,
    });

    const [disciplines, setDisciplines] = useState<Discipline[]>([]);
    const [domaines, setDomaines] = useState<Domaine[]>([]);
    const [formats, setFormats] = useState<Format[]>([]);

    const [selectedDomaine, setSelectedDomaine] = useState<number | null>(tournament.domaineId);

    const [dates, setDates] = useState({
        dateDebutTournoi: tournament.dateDebutTournoi,
        dateFinTournoi: tournament.dateFinTournoi,
        dateDebutInscription: tournament.dateDebutInscription,
        dateFinInscription: tournament.dateFinInscription
    });

    const handleDateChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        const { name, value } = e.target;
        setDates((prevDates) => {
            let updatedDates = { ...prevDates, [name]: value };

            // Validation : la date de fin doit être après la date de début
            if ((name === "dateDebutTournoi" && updatedDates.dateFinTournoi && value > updatedDates.dateFinTournoi) ||
                (name === "dateFinTournoi" && updatedDates.dateDebutTournoi && value < updatedDates.dateDebutTournoi) ||
                (name === "dateDebutInscription" && updatedDates.dateFinInscription && value > updatedDates.dateFinInscription) ||
                (name === "dateFinInscription" && updatedDates.dateDebutInscription && value < updatedDates.dateDebutInscription)) {
                show("La date de fin doit être après la date de début.", "error");
                return prevDates;
            }
            return updatedDates;
        });
    };

    const handleDomaineChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        setSelectedDomaine(parseInt(event.target.value));
    };

    const handleInputChange = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement | HTMLSelectElement>) => {
        const { name, value } = e.target;

        setFormData((prev) => ({
            ...prev,
            [name]:
                name === "cashPrize" ||
                name === "disciplineId" ||
                name === "formatId"
                    ? Number(value)
                    : value,
        }));
    };

    useEffect(() => {
        fetchAllDisciplines().then((data: Discipline[]) => { setDisciplines(data); });
        fetchAllDomaines().then((data: Domaine[]) => { setDomaines(data); });
        fetchAllFormats().then((data: Format[]) => { setFormats(data); });
    }, []);

    return (
        <div className={styles.modalContainer}>
            <h2 className={styles.title}>Modification du tournoi {formData.nom}</h2>
            <form className={styles.form} onSubmit={async (e) => {
                    e.preventDefault();

                    const tournamentData: Tournament = {
                        ...tournament,
                        nom: formData.nom,
                        cashPrize: formData.cashPrize,
                        description: formData.description,
                        dateDebutTournoi: dates.dateDebutTournoi,
                        dateFinTournoi: dates.dateFinTournoi,
                        dateDebutInscription: dates.dateDebutInscription,
                        dateFinInscription: dates.dateFinInscription,
                        responsableId: userId,
                        domaineId: selectedDomaine ?? 0,
                        disciplineId: formData.disciplineId,
                        formatId: formData.formatId,
                    };

                    try {
                        const result = await updateTournament(tournament.id,tournamentData,token);
                        if (result) {
                            show("Tournoi modifié avec succès","success");
                            onClose();
                        }
                    } catch (error: any) {
                        show(error.message, "error");
                    }
                }}>
                {/* Titre */}
                <div className={styles.inputGroup}>
                    <label className={styles.label}>Nom du tournoi</label>
                    <TextField size="small" fullWidth name="nom" required value={formData.nom} onChange={handleInputChange} />
                </div>
                {/* Dates inscription */}
                <div className={styles.row}>
                    <TextField label="Début inscription" type="date" size="small" InputLabelProps={{ shrink: true }} fullWidth 
                    onChange={handleDateChange} 
                    name="dateDebutInscription" 
                    value={dates.dateDebutInscription} />
                    <TextField label="Fin inscription" type="date" size="small" InputLabelProps={{ shrink: true }} fullWidth 
                    onChange={handleDateChange} 
                    name="dateFinInscription" 
                    value={dates.dateFinInscription}
                    disabled={!dates.dateDebutInscription}
                    />
                </div>
                
                {/* Dates tournoi */}
                <div className={styles.row}>
                    <TextField label="Date début tournoi" type="date" size="small" InputLabelProps={{ shrink: true }} fullWidth
                    onChange={handleDateChange}
                    name="dateDebutTournoi"
                    value={dates.dateDebutTournoi}
                    disabled={!dates.dateFinInscription}
                    />
                    <TextField label="Date fin tournoi" type="date" size="small" InputLabelProps={{ shrink: true }} fullWidth
                    onChange={handleDateChange}
                    name="dateFinTournoi"
                    value={dates.dateFinTournoi}
                    disabled={!dates.dateDebutTournoi}
                    />
                </div>

                {/* Domaine */}
                <div className={styles.inputGroup}>
                    <label className={styles.label}>Domaine du tournoi</label>
                    <RadioGroup
                        row
                        name="domaine"
                        className={styles.radioGroup}
                        value={selectedDomaine}
                        onChange={handleDomaineChange}
                    >
                        {domaines.map((domaine) => (
                            <FormControlLabel key={domaine.id} value={domaine.id} control={<Radio />} label={domaine.domaine} />
                        ))}
                    </RadioGroup>
                </div>

                {/* Discipline */}
                <select className={styles.select} name="discipline" required value={formData.disciplineId} onChange={handleInputChange} disabled={selectedDomaine === null}>
                    {selectedDomaine === null ? <option>Veuillez sélectionner un domaine</option> 
                        : disciplines
                            .filter(d => selectedDomaine ? d.domaineId === selectedDomaine : true)
                            .map((discipline) => (
                                <option key={discipline.id} value={discipline.id}>{discipline.discipline}</option>
                    ))}
                </select>

                {/* Format */}
                <select className={styles.select} name="format" required value={formData.formatId} onChange={handleInputChange}>
                     <option value="">Sélectionnez un format</option>
                    {formats.map((format) => (
                        <option key={format.id} value={format.id}>{format.format}</option>
                    ))}
                </select>

                {/* Prix */}
                <div className={styles.inputGroup}>
                    <label className={styles.label}>Prix</label>
                    <TextField size="small" type="number" fullWidth name="cashPrize" value={formData.cashPrize} onChange={handleInputChange} InputProps={{ endAdornment: <span>$</span> }} />
                </div>

                {/* Description */}
                <div className={styles.inputGroup}>
                    <label className={styles.label}>Description</label>
                    <textarea className={styles.textarea} name="description" value={formData.description} onChange={handleInputChange} rows={4} />
                </div>

                {/* Bouton */}
                <Button variant="contained" color="primary" fullWidth type="submit">
                    Modifier le tournoi
                </Button>
            </form>
        </div>
    );
}