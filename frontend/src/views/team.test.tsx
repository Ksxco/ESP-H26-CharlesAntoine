import { render, screen } from '@testing-library/react';
import { describe, test, expect, vi } from 'vitest';
import '@testing-library/jest-dom/vitest';

import { AddTeamForm } from '../Components/Modal/Team/addTeam';
import { configureStore } from '@reduxjs/toolkit';
import { Provider } from 'react-redux';
import { NotificationProvider } from '../Components/context/NotificationContext';

vi.mock('../../services/teamService', () => ({
    addTeam: vi.fn(() =>
        Promise.resolve({
            id: 1,
            nomEquipe: 'Costco Esport'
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

describe('Team Form', () => {
    test("Le formulaire d'equipe s'affiche", () => {
        const onTeamCreated = vi.fn();
        const onClose = vi.fn();

        render(
            <Provider store={mockStore}>
                <NotificationProvider>
                    <AddTeamForm
                        onTeamCreated={onTeamCreated}
                        onClose={onClose}
                    />
                </NotificationProvider>
            </Provider>
        );

        expect(
            screen.getByLabelText(/Nom de l'équipe/i)
        ).toBeInTheDocument();

        expect(
            screen.getByRole('button', {
                name: /Créer l'équipe/i
            })
        ).toBeInTheDocument();
    });
});