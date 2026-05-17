import {
  TextField,
  FormControlLabel,
  Button,
  RadioGroup,
  Radio,
  InputAdornment,
  FormControl,
  InputLabel,
  OutlinedInput,
  Select,
  MenuItem,
  type SelectChangeEvent
} from "@mui/material";
import { LocalizationProvider } from "@mui/x-date-pickers";
import { AdapterDayjs } from "@mui/x-date-pickers/AdapterDayjs";
import { DatePicker } from "@mui/x-date-pickers";
import dayjs, { Dayjs } from "dayjs";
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

export function UpdateTournamentForm({ tournament, onClose, onTournamentUpdated } : { tournament: Tournament, onClose: () => void, onTournamentUpdated: (tournament: Tournament) => void }) {
    const token = useSelector((state: any) => state.auth.accessToken);
    const userId = useSelector((state: any) => state.auth.user?.id);
    const { show } = useNotification();

    const [formData, setFormData] = useState({
        nom: tournament.nom,
        cashprize:
            tournament.cashprize !== null &&
            tournament.cashprize !== undefined
                ? String(tournament.cashprize)
                : "",
        description: tournament.description ?? "",
        disciplineId: tournament.disciplineId,
        domaineId: tournament.domaineId,
        formatId: tournament.formatId,
    });

    const [disciplines, setDisciplines] = useState<Discipline[]>([]);
    const [domaines, setDomaines] = useState<Domaine[]>([]);
    const [formats, setFormats] = useState<Format[]>([]);

    const [selectedDomaine, setSelectedDomaine] = useState<number | null>(tournament.domaineId);

    const [dates, setDates] = useState({
        dateDebutTournoi: dayjs(tournament.dateDebutTournoi.split("T")[0]),
        dateFinTournoi: dayjs(tournament.dateFinTournoi.split("T")[0]),
        dateDebutInscription: dayjs(tournament.dateDebutInscription.split("T")[0]),
        dateFinInscription: dayjs(tournament.dateFinInscription.split("T")[0])
    });

    const handleDateChange = (name: string, value: Dayjs | null) => {
        if (!value) return;

        const updatedDates = {
            ...dates,
            [name]: value
        };

        const {
            dateDebutInscription,
            dateFinInscription,
            dateDebutTournoi,
            dateFinTournoi
        } = updatedDates;

        if (dateFinInscription && dateFinInscription.isBefore(dateDebutInscription)) {
            show("La fin des inscriptions doit être après le début des inscriptions.","error");
            return;
        }

        if (dateDebutTournoi && dateDebutTournoi.isBefore(dateFinInscription)) {
            show("Le tournoi doit commencer après la fin des inscriptions.","error");
            return;
        }

        if (dateFinTournoi && dateFinTournoi.isBefore(dateDebutTournoi)) {
            show("La fin du tournoi doit être après le début du tournoi.","error");
            return;
        }

        setDates(updatedDates);
    };

    const handleDomaineChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        setSelectedDomaine(parseInt(event.target.value));
    };

    const handleChange = (
        e:
            | React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement>
            | SelectChangeEvent<string | number>
    ) => {
        const { name, value } = e.target;

        const numericFields = [
            "disciplineId",
            "formatId",
            "domaineId"
        ];

        setFormData((prev) => ({
            ...prev,
            [name]: numericFields.includes(name)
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
            <h2 className={styles.title}>Modification du tournoi {tournament.nom}</h2>
            <form className={styles.form} onSubmit={async (e) => {
                    e.preventDefault();

                    const tournamentData: Tournament = {
                        ...tournament,
                        nom: formData.nom,
                        cashprize: Number(formData.cashprize),
                        description: formData.description,
                        dateDebutTournoi: dates.dateDebutTournoi.format("YYYY-MM-DD"),
                        dateFinTournoi: dates.dateFinTournoi.format("YYYY-MM-DD"),
                        dateDebutInscription: dates.dateDebutInscription.format("YYYY-MM-DD"),
                        dateFinInscription: dates.dateFinInscription.format("YYYY-MM-DD"),
                        responsableId: userId,
                        domaineId: selectedDomaine ?? 0,
                        disciplineId: formData.disciplineId,
                        formatId: formData.formatId,
                    };

                    try {
                        const result = await updateTournament(tournamentData, token);
                        if (result) {
                            onTournamentUpdated(result);
                            show("Tournoi modifié avec succès","success");
                            onClose();
                        }
                    } catch (error: any) {
                        show(error.message, "error");
                    }
                }}>
                {/* Titre */}
                <div className={styles.inputGroup}>
                    <TextField fullWidth label="Nom du tournoi" name="nom" required value={formData.nom} onChange={handleChange} />
                </div>
                <LocalizationProvider dateAdapter={AdapterDayjs}>
                    {/* Dates inscription */}
                    <div className={styles.row}>
                        <DatePicker
                            label="Début des inscriptions"
                            value={dates.dateDebutInscription}
                            onChange={(value) =>
                                handleDateChange(
                                    "dateDebutInscription",
                                    value
                                )
                            }
                        />
                        <DatePicker
                            label="Fin des inscriptions"
                            value={dates.dateFinInscription}
                            onChange={(value) =>
                                handleDateChange(
                                    "dateFinInscription",
                                    value
                                )
                            }
                            minDate={dates.dateDebutInscription}
                        />

                    </div>

                    {/* Dates tournoi */}
                    <div className={styles.row}>
                        <DatePicker
                            label="Début du tournoi"
                            value={dates.dateDebutTournoi}
                            onChange={(value) =>
                                handleDateChange(
                                    "dateDebutTournoi",
                                    value
                                )
                            }
                            minDate={dates.dateFinInscription}
                        />
                        <DatePicker
                            label="Fin du tournoi"
                            value={dates.dateFinTournoi}
                            onChange={(value) =>
                                handleDateChange(
                                    "dateFinTournoi",
                                    value
                                )
                            }
                            minDate={dates.dateDebutTournoi}
                        />
                    </div>
                </LocalizationProvider>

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
                <FormControl fullWidth>
                    <InputLabel>Discipline</InputLabel>
                    <Select
                        value={formData.disciplineId}
                        name="disciplineId"
                        required
                        onChange={handleChange}
                        label="Discipline"
                    >
                        {disciplines
                            .filter(d =>
                                selectedDomaine
                                    ? d.domaineId === selectedDomaine
                                    : true
                            )
                            .map((discipline) => (
                                <MenuItem
                                    key={discipline.id}
                                    value={discipline.id}
                                >
                                    {discipline.discipline}
                                </MenuItem>
                            ))}
                    </Select>
                </FormControl>

                {/* Format */}
                <FormControl fullWidth>
                    <InputLabel>Format</InputLabel>
                    <Select
                        name="formatId"
                        required
                        value={formData.formatId.toString()}
                        onChange={handleChange}
                        label="Format"
                    >
                        <MenuItem value="">
                            Sélectionnez un format
                        </MenuItem>

                        {formats.map((format) => (
                            <MenuItem
                                key={format.id}
                                value={format.id}
                            >
                                {format.format}
                            </MenuItem>
                        ))}
                    </Select>
                </FormControl>

                {/* Prix */}
                <div className={styles.inputGroup}>
                    <FormControl fullWidth>
                        <InputLabel htmlFor="cashPrize">
                            Prix
                        </InputLabel>

                        <OutlinedInput
                            id="cashPrize"
                            name="cashPrize"
                            required
                            value={formData.cashprize ?? ""}
                            onChange={handleChange}
                            label="Prix"
                            type="number"
                            startAdornment={
                                <InputAdornment position="start">
                                    $
                                </InputAdornment>
                            }
                            inputProps={{
                                step: "0.01",
                                min: 0
                            }}
                        />
                    </FormControl>
                </div>

                {/* Description */}
                <div className={styles.inputGroup}>
                    <TextField label="Description" name="description" multiline value={formData.description} onChange={handleChange} rows={4} />
                </div>

                {/* Bouton */}
                <Button variant="contained" color="primary" fullWidth type="submit">
                    Modifier le tournoi
                </Button>
            </form>
        </div>
    );
}