import { createContext, useContext, useState } from "react";
import { GlobalSnackbar } from "./GlobalSnackbar";

type Severity = 'success' | 'error' | 'warning' | 'info';

type NotificationState = {
    open: boolean;
    message: string;
    severity: Severity;
};

type ContextType = {
    show: (message: string, severity?: Severity) => void;
};

const NotificationContext = createContext<ContextType | undefined>(undefined);

export const useNotification = () => {
    const ctx = useContext(NotificationContext);
    if (!ctx) throw new Error("Missing provider");
    return ctx;
};

export const NotificationProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
    const [state, setState] = useState<NotificationState>({
        open: false,
        message: '',
        severity: 'success'
    });

    const show = (message: string, severity: Severity = "error") => {
        setState({
            open: true,
            message,
            severity
        });
    };

    const close = () => setState(prev => ({...prev, open: false}));

    return (
        <NotificationContext.Provider value={{ show }}>
            {children}

            <GlobalSnackbar
                open={state.open}
                message={state.message}
                severity={state.severity}
                onClose={close}
            />
        </NotificationContext.Provider>
    );
};
