import { Button, Dialog, DialogActions, DialogContent, DialogTitle, Typography } from "@mui/material";
import { useSelector } from "react-redux";
import { deleteTeam } from "../../api/team";
import type { Team } from "../../../Models/Team";
import { useNotification } from "../../context/NotificationContext";
import type { ApiError } from "../../../Models/ApiError";

export function DeleteTeam({ team, onClose, onTeamDeleted } : { team: Team, onClose: () => void, onTeamDeleted: (teamId: number) => void }){
    const token = useSelector((state: any) => state.auth.accessToken);
    const { show } = useNotification()

    async function handleDeleteTeam() {
        try {
            await deleteTeam(team.id, token);
            onTeamDeleted(team.id);
            onClose();
        } catch (error) {
            const apiError = error as ApiError;
            show(apiError.message, "error")
        }
    }

    return(
        <Dialog open={true}>
            <DialogTitle>
                Supprimer l'équipe
            </DialogTitle>

            <DialogContent>
                <Typography>
                    Êtes-vous certain de vouloir supprimer l'équipe?{" "}
                    <strong>{team?.nomEquipe}</strong> ?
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
                    onClick={() => handleDeleteTeam()}
                    color="error"
                    variant="contained"
                >
                    Supprimer
                </Button>
            </DialogActions>
        </Dialog>
    );
}