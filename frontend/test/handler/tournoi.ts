import { http, HttpResponse } from "msw";
import type { Tournament } from "../../src/Models/Tournament";

export const tournoiHandlers = [
    http.get("/Tournoi/getAllTournois", () => {
        const tournois: Tournament[] = [
            {
                id: 1,
                nom: "Tournoi de test",
                description: "Un tournoi pour les tests",
                dateDebutTournoi: "2024-07-01T00:00:00Z",
                dateFinTournoi: "2024-07-10T00:00:00Z",
                dateDebutInscription: "2024-06-01T00:00:00Z",
                dateFinInscription: "2024-06-30T00:00:00Z",
                archive: false,
                cashPrize: 1000,
                dateCreation: "2024-06-01T00:00:00Z",
                datePublication: null,
                responsableId: 1,
                domaineId: 1,
                disciplineId: 1,
                etatId: 1,
                formatId: 1,
                bracket: null,
                isBracketGenerated: false,
                listeEquipes: []
            }
        ];

        return HttpResponse.json(tournois);
    }),

    http.get("/Tournoi/getTournoiById/:id", ({ params }) => {
        const { id } = params;

        if (id === "1") {
            const tournoi: Tournament = {
                id: 1,
                nom: "Tournoi de test",
                description: "Un tournoi pour les tests",
                dateDebutTournoi: "2024-07-01T00:00:00Z",
                dateFinTournoi: "2024-07-10T00:00:00Z",
                dateDebutInscription: "2024-06-01T00:00:00Z",
                dateFinInscription: "2024-06-30T00:00:00Z",
                archive: false,
                cashPrize: 1000,
                dateCreation: "2024-06-01T00:00:00Z",
                datePublication: null,
                responsableId: 1,
                domaineId: 1,
                disciplineId: 1,
                etatId: 1,
                formatId: 1,
                bracket: null,
                isBracketGenerated: false,
                listeEquipes: []
            };

            return HttpResponse.json(tournoi);
        }

        return HttpResponse.json(
            { message: "Tournoi non trouvé" },
            { status: 404 }
        );
    }),

    http.post("/Tournoi/create", async ({ request }) => {
        const tournoiData = await request.json() as Tournament;

        if (tournoiData.nom && tournoiData.dateDebutTournoi && tournoiData.dateFinTournoi) {
            return HttpResponse.json(
                { message: "Tournoi créé avec succès" },
                { status: 201 }
            );
        }

        return HttpResponse.json(
            { message: "Données de tournoi invalides" },
            { status: 400 }
        );
    }),

    http.put("/Tournoi/update", async ({ request }) => {
        const tournoiData = await request.json() as Tournament;

        if (
            tournoiData.id &&
            tournoiData.nom &&
            tournoiData.dateDebutTournoi &&
            tournoiData.dateFinTournoi
        ) {
            return HttpResponse.json(
                { message: "Tournoi mis à jour avec succès" },
                { status: 200 }
            );
        }

        return HttpResponse.json(
            { message: "Données de tournoi invalides" },
            { status: 400 }
        );
    }),

    http.delete("/Tournoi/delete", ({ request }) => {
        const url = new URL(request.url);
        const id = url.searchParams.get("id");

        if (id === "1") {
            return HttpResponse.json(
                { message: "Tournoi supprimé avec succès" },
                { status: 200 }
            );
        }

        return HttpResponse.json(
            { message: "Tournoi non trouvé" },
            { status: 404 }
        );
    }),
];