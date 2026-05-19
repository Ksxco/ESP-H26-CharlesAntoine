import { render, screen } from '@testing-library/react';
import { describe, test, expect, vi } from 'vitest';
import '@testing-library/jest-dom/vitest';

import { CreateTournamentForm } from '../Components/Modal/Tournament/addTournament';
import { configureStore } from '@reduxjs/toolkit';
import { Provider } from 'react-redux';
import { NotificationProvider } from '../Components/context/NotificationContext';

vi.mock('../../services/tournamentService', () => ({
    createTournament: vi.fn(() =>
        Promise.resolve({
            id: 1,
            nom: 'Tournoi Rocket League'
        })
    )
}));

const mockStore = configureStore({
    reducer: {
        auth: () => ({
            accessToken: 'fake-token',
            user: {
                id: 1
            }
        })
    }
});

describe('Tournament Form', () => {

    test("Le formulaire de tournoi s'affiche", () => {
        const onTournamentCreated = vi.fn();
        const onClose = vi.fn();

        render(
            <Provider store={mockStore}>
                <NotificationProvider>
                    <CreateTournamentForm
                        onTournamentCreated={onTournamentCreated}
                        onClose={onClose}
                    />
                </NotificationProvider>
            </Provider>
        );

        expect(
            screen.getByLabelText(/Nom du tournoi/i)
        ).toBeInTheDocument();

        expect(
            screen.getByRole('button', {
                name: /Créer le tournoi/i
            })
        ).toBeInTheDocument();
    });
});