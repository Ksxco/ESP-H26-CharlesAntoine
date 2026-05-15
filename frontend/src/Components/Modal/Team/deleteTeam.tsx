import { Button, Dialog, DialogActions, DialogContent, DialogTitle, Typography } from "@mui/material";
import { useSelector } from "react-redux";
import { deleteTeam } from "../../api/team";
import type { Team } from "../../../Models/Team";

export function DeleteTeam({ team, onClose } : { team: Team, onClose: () => void }){
    const token = useSelector((state: any) => state.auth.accessToken);
    const userId = useSelector((state: any) => state.auth.user?.id);

    async function handleDeleteTeam() {
        await deleteTeam(team.id, userId, token);
    }

    return(
        <Dialog open={false}>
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