import { Button, Dialog, DialogActions, DialogContent, DialogTitle, Typography } from "@mui/material";
import { useSelector } from "react-redux";
import { deleteTournament } from "../../api/tournament";
import type { Tournament } from "../../../Models/Tournament";
import { useNotification } from "../../context/NotificationContext";
import type { ApiError } from "../../../Models/ApiError";

export function DeleteTournament({ tournament, onClose, onTournamentDeleted } : { tournament: Tournament, onClose: () => void, onTournamentDeleted: () => void }){
    const token = useSelector((state: any) => state.auth.accessToken);
    const { show } = useNotification();

    async function handleDeleteTournament() {
        try{
            await deleteTournament(tournament.id, token);
            onTournamentDeleted();
            show("Le tournoi a été supprimé avec succès", `success`);
            onClose()
        } catch(error) {
            const apiError = error as ApiError;
            show(apiError.message, "error");
        }
    }

    return(
        <Dialog open={true}>
            <DialogTitle>
                Supprimer le tournoi
            </DialogTitle>

            <DialogContent>
                <Typography>
                    Êtes-vous certain de vouloir supprimer le tournoi{" "}
                    <strong>{tournament.nom}</strong> ?
                </Typography>

                <Typography sx={{ mt: 2, color: 'error.main' }}>
                    Cette action est permanente et ne peut pas être annulée.
                </Typography>
            </DialogContent>

            <DialogActions>
                <Button
                    onClick={onClose}
                    variant="outlined"
                >
                    Annuler
                </Button>

                <Button
                    onClick={() => handleDeleteTournament()}
                    color="error"
                    variant="contained"
                >
                    Supprimer
                </Button>
            </DialogActions>
        </Dialog>
    );
}