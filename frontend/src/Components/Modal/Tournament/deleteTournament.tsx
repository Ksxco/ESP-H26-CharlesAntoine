import { Button, Dialog, DialogActions, DialogContent, DialogTitle, Typography } from "@mui/material";
import { useSelector } from "react-redux";
import { deleteTournament } from "../../api/tournament";
import type { Tournament } from "../../../Models/Tournament";

export function DeleteTournament({ tournament, onClose } : { tournament: Tournament, onClose: () => void }){
    const token = useSelector((state: any) => state.auth.accessToken);

    async function handleDeleteTournament() {
        await deleteTournament(tournament.id, token);
    }

    return(
        <Dialog open={false}>
            <DialogTitle>
                Supprimer le tournoi
            </DialogTitle>

            <DialogContent>
                <Typography>
                    Êtes-vous certain de vouloir supprimer le tournoi{" "}
                    <strong>{tournament?.nom}</strong> ?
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