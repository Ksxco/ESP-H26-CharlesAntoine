import React from "react";
import Modal from "@mui/material/Modal";
import Box from "@mui/material/Box";

interface ModalComponentProps {
    trigger: React.ReactNode;
    content: React.ReactNode;
}

export const ModalComponent: React.FC<ModalComponentProps> = ({ trigger, content }) => {
    const [open, setOpen] = React.useState(false);
    const handleOpen = () => setOpen(true);
    const handleClose = () => setOpen(false);

    return (
        <>
            <div onClick={handleOpen} style={{ display: "inline-block" }}>
                {trigger}
            </div>
            <Modal open={open} onClose={handleClose} aria-labelledby="popup-modal-title" aria-describedby="popup-modal-description">
                <Box
                    sx={{
                        position: "absolute",
                        top: "50%",
                        left: "50%",
                        transform: "translate(-50%, -50%)",
                        width: 400,
                        border: "2px solid #444444",
                        borderRadius: "8px",
                        boxShadow: 24,
                    }}
                >
                    {content}
                </Box>
            </Modal>
        </>
    );
};