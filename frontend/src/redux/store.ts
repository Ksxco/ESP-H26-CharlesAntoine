import { configureStore } from '@reduxjs/toolkit';
import authentificationReducer from './reducers'

//Le store reçoit les reducers de l'application
export const store = configureStore({
    reducer: {
        authentifier: authentificationReducer,
    },
});

//On retourne le type de dispatch pour le réutiliser ailleurs avec TypeScript
export type AppDispatch = typeof store.dispatch;

//On retourne le type du state pour le réutiliser ailleurs avec TypeScript
export type RootState = ReturnType<typeof store.getState>;