import React from "react";
import Modal from "@mui/material/Modal";
import Box from "@mui/material/Box";

export function ModalComponent({ open, handleClose, content } : { open: boolean, handleClose: () => void, content: React.ReactNode }) {
    return (
        <Modal open={open} onClose={handleClose} aria-labelledby="modal-title" aria-describedby="modal-description">
            <Box sx={{ position: "absolute", top: "50%", left: "50%", transform: "translate(-50%, -50%)", bgcolor: "background.paper", boxShadow: 24, p: 4 }}>
                {content}
            </Box>
        </Modal>
    );
}