import { Snackbar, Alert } from '@mui/material';

type Props = {
    open: boolean;
    message: string;
    severity:
        | 'success'
        | 'error'
        | 'warning'
        | 'info';
    onClose: () => void;
};

export function GlobalSnackbar({ open, message, severity, onClose }: Props) {
    return (
        <Snackbar
            open={open}
            autoHideDuration={2000}
            onClose={onClose}
            anchorOrigin={{
                vertical: 'bottom',
                horizontal: 'right'
            }}
        >
            <Alert severity={severity} variant="filled">
                {message}
            </Alert>
        </Snackbar>
    );
}