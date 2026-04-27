import userEvent from '@testing-library/user-event';
import { render, screen } from '@testing-library/react';
import { Tournaments } from './tournament';
import { describe, test, expect } from 'vitest';
import '@testing-library/jest-dom';

const user = userEvent.setup();

describe('Tournaments', () => {
    test('renders the tournament page', () => {
        render(<Tournaments />);
        const titleElement = screen.getByText(/TOURNOIS/i);
        expect(titleElement).toBeInTheDocument();
    });

    test('opens the create tournament modal when the button is clicked', async () => {
        render(<Tournaments />);
        const createButton = screen.getByRole('button', { name: /Créer un tournoi/i });
        await user.click(createButton);
        const modalTitle = await screen.findByText(/Ajout d'un tournoi/i);
        expect(modalTitle).toBeInTheDocument();
    });

    test('fetches and displays tournaments', async () => {
        render(<Tournaments />);
        const tournamentName = await screen.findByText(/Tournoi de test/i);
        expect(tournamentName).toBeInTheDocument();
    });
});