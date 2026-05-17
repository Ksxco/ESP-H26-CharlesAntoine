import {
  TextField,
  FormControlLabel,
  Button,
  RadioGroup,
  Radio,
  type SelectChangeEvent,
  FormControl,
  InputLabel,
  Select,
  MenuItem,
  OutlinedInput,
  InputAdornment
} from "@mui/material";
import { LocalizationProvider } from "@mui/x-date-pickers";
import { AdapterDayjs } from "@mui/x-date-pickers/AdapterDayjs";
import { DatePicker } from "@mui/x-date-pickers";
import { Dayjs } from "dayjs";
import styles from "../../../Components/css/create.module.css";
import { useEffect, useState } from "react";
import { useSelector } from "react-redux";
import { fetchAllDisciplines } from "../../api/discipline";
import { fetchAllFormats } from "../../api/format";
import { fetchAllDomaines } from "../../api/domaine";
import type { Discipline } from "../../../Models/Discipline";
import type { Format } from "../../../Models/Format";
import type { Domaine } from "../../../Models/Domaine";
import { createTournament } from "../../api/tournament";
import type { Tournament } from "../../../Models/Tournament";
import { useNotification } from "../../context/NotificationContext";

export function CreateTournamentForm({ onClose, onTournamentCreated } : { onClose: () => void, onTournamentCreated: (tournament: Tournament) => void }) {
    const token = useSelector((state: any) => state.auth.accessToken);
    const userId = useSelector((state: any) => state.auth.user.id);
    const { show } = useNotification();

    const [formData, setFormData] = useState({
        nom: "",
        cashprize: "",
        description: "",
        disciplineId: 0,
        domaineId: 0,
        formatId: 0
    });

    const [disciplines, setDisciplines] = useState<Discipline[]>([]);
    const [domaines, setDomaines] = useState<Domaine[]>([]);
    const [formats, setFormats] = useState<Format[]>([]);

    const [selectedDomaine, setSelectedDomaine] = useState<number | null>(null);

    const [dates, setDates] = useState<{
        dateDebutTournoi: Dayjs | null;
        dateFinTournoi: Dayjs | null;
        dateDebutInscription: Dayjs | null;
        dateFinInscription: Dayjs | null;
    }>({
        dateDebutTournoi: null,
        dateFinTournoi: null,
        dateDebutInscription: null,
        dateFinInscription: null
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
            <h2 className={styles.title}>Ajout d'un tournoi</h2>
            <form
                className={styles.form}
                onSubmit={async (e) => {
                    e.preventDefault();

                    if (
                        !dates.dateDebutTournoi ||
                        !dates.dateFinTournoi ||
                        !dates.dateDebutInscription ||
                        !dates.dateFinInscription
                    ) {
                        show("Veuillez remplir toutes les dates", "error");
                        return;
                    }

                    const tournamentData: Tournament = {
                        id: 0,
                        nom: formData.nom,
                        cashprize: Number(formData.cashprize),
                        description: formData.description,

                        dateDebutTournoi: dates.dateDebutTournoi.format("YYYY-MM-DD"),
                        dateFinTournoi: dates.dateFinTournoi.format("YYYY-MM-DD"),
                        dateDebutInscription: dates.dateDebutInscription.format("YYYY-MM-DD"),
                        dateFinInscription: dates.dateFinInscription.format("YYYY-MM-DD"),

                        archive: false,
                        dateCreation: new Date().toISOString(),
                        datePublication: null,

                        responsableId: userId,
                        etatId: 1,

                        domaineId: selectedDomaine ?? 0,
                        disciplineId: Number(formData.disciplineId),
                        formatId: Number(formData.formatId),

                        bracket: null,
                        isBracketGenerated: false,
                        listeEquipes: []
                    };

                    try {
                        const result = await createTournament(
                            tournamentData,
                            token
                        );

                        if (result) {
                            onTournamentCreated(result);
                            show(
                                "Tournoi créé avec succès",
                                "success"
                            );
                            onClose();
                        }
                    } catch (error: any) {
                        show(error.message, "error");
                    }
                }}
            >
                {/* Nom */}
                <div>
                    <TextField
                        fullWidth
                        label="Nom du tournoi"
                        name="nom"
                        required
                        value={formData.nom}
                        onChange={handleChange}
                    />
                </div>

                <LocalizationProvider dateAdapter={AdapterDayjs}>
                    {/* Dates inscription */}
                    <div className={styles.row}>
                        <DatePicker
                            label="Début des inscriptions"
                            onChange={(value) =>
                                handleDateChange(
                                    "dateDebutInscription",
                                    value
                                )
                            }
                        />

                        <DatePicker
                            label="Fin des inscriptions"
                            onChange={(value) =>
                                handleDateChange(
                                    "dateFinInscription",
                                    value
                                )
                            }
                        />
                    </div>

                    {/* Dates tournoi */}
                    <div className={styles.row}>
                        <DatePicker
                            label="Début du tournoi"
                            onChange={(value) =>
                                handleDateChange(
                                    "dateDebutTournoi",
                                    value
                                )
                            }
                        />

                        <DatePicker
                            label="Fin du tournoi"
                            onChange={(value) =>
                                handleDateChange(
                                    "dateFinTournoi",
                                    value
                                )
                            }
                        />
                    </div>
                </LocalizationProvider>

                {/* Domaine */}
                <div className={styles.inputGroup}>
                    <label className={styles.label}>
                        Domaine du tournoi
                    </label>

                    <RadioGroup
                        row
                        name="domaine"
                        className={styles.radioGroup}
                        value={selectedDomaine}
                        onChange={handleDomaineChange}
                    >
                        {domaines.map((domaine) => (
                            <FormControlLabel
                                key={domaine.id}
                                value={domaine.id}
                                control={<Radio />}
                                label={domaine.domaine}
                            />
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
                        displayEmpty
                    >
                        <MenuItem value="">
                            Sélectionnez une discipline
                        </MenuItem>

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
                        value={formData.formatId}
                        onChange={handleChange}
                        label="Format"
                        displayEmpty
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
                            name="cashprize"
                            value={formData.cashprize}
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
                <div>
                    <TextField
                        fullWidth
                        label="Description"
                        name="description"
                        multiline
                        rows={4}
                        value={formData.description}
                        onChange={handleChange}
                    />
                </div>

                {/* Bouton */}
                <Button
                    variant="contained"
                    color="primary"
                    fullWidth
                    type="submit"
                >
                    Créer le tournoi
                </Button>
            </form>
        </div>
    );
}