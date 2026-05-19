import React from "react";
import { Layout } from "../layout";

export const Home: React.FC = () => {
    return (
        <Layout>
            <div style={{ padding: '20px' }}>
                <h1>Bienvenue sur Challenger</h1>
                <p>Votre plateforme de gestion de tournois et d'équipes pour les compétitions de jeux vidéo.</p>
                <p>Explorez les tournois à venir, gérez vos équipes et suivez vos performances.</p>
                <p>Connectez-vous pour accéder à votre profil et à vos équipes, ou inscrivez-vous pour rejoindre la communauté Challenger !</p>
            </div>
        </Layout>
    );
}