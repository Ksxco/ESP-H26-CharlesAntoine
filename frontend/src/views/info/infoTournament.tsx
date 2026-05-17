import { useNavigate, useParams } from "react-router";
import { useEffect, useState } from "react";
import { useSelector } from "react-redux";
import { Button, Card } from "@mui/material";
import styles from "../../Components/css/tournament.module.css";

import type { Tournament } from "../../Models/Tournament";

import { fetchDisciplineById } from "../../Components/api/discipline";
import { fetchDomaineById } from "../../Components/api/domaine";
import { fetchEtatById } from "../../Components/api/etat";
import { fetchFormatById } from "../../Components/api/format";
import { fetchTournamentById } from "../../Components/api/tournament";

import { ModalComponent } from "../../Components/Modal";
import { UpdateTournamentForm } from "../../Components/Modal/Tournament/editTournament";
import { DeleteTournament } from "../../Components/Modal/Tournament/deleteTournament";
import { RegisterTournament } from "../../Components/Modal/Tournament/registerTournament";
import { Layout } from "../../layout";
import { fetchTeamsByTournamentId } from "../../Components/api/team";
import { GenerateBracket } from "../../Components/Modal/Tournament/generateBracket";
import BracketView from "../bracket";
import { mapBracket } from "../../Components/mapper/bracketMapper";


export function InfoTournament() {
    const id = useParams();
    const [tournament, setTournament] = useState<Tournament | null>(null);
    const [discipline, setDiscipline] = useState<string>("");
    const [domaine, setDomaine] = useState<string>("");
    const [etat, setEtat] = useState<string>("");
    const [format, setFormat] = useState<string>("");
    const [listRegistration, setListRegistration] = useState<string[]>([]);
    const user = useSelector((state: any) => state.auth.user);
    const navigate = useNavigate()

    const [modalContent, setModalContent] = useState<React.ReactNode>(null);
    const [open, setOpen] = useState(false);
    const [isVisible, setIsVisible] = useState(false);

    async function handleOpenUpdate() {
        setModalContent(<UpdateTournamentForm 
            tournament={tournament!} 
            onClose={() => setOpen(false)} 
            onTournamentUpdated={(updatedTournament) => {
                setTournament(updatedTournament);
            }} 
        />)
        setOpen(true);
    }

    async function handleOpenDelete() {
        setModalContent(<DeleteTournament
            tournament={tournament!}
            onClose={() => setOpen(false)}
            onTournamentDeleted={() => {
                navigate("/tournaments")
            }}
        />)
        setOpen(true);
    }

    const handleOpenRegister = () => {
        if (tournament) {
            setModalContent(<RegisterTournament tournament={tournament} />);
            setOpen(true);
        }
    }

    const handleOpenGenerate = () => {
        if (tournament) {
            setModalContent(<GenerateBracket setOpen={setOpen} />);
            setOpen(true);
        }
    }

    useEffect(() => {
        const loadData = async () => {
            if (!id.id) {
                throw new Error("ID du tournoi manquant dans l'URL.");
            }

            const tournamentData = await fetchTournamentById(parseInt(id.id));
            const [
                disciplineData,
                domaineData,
                etatData,
                formatData,
                teamsData
            ] = await Promise.all([
                fetchDisciplineById(tournamentData.disciplineId),
                fetchDomaineById(tournamentData.domaineId),
                fetchEtatById(tournamentData.etatId),
                fetchFormatById(tournamentData.formatId),
                fetchTeamsByTournamentId(tournamentData.id)
            ]);

            console.log(teamsData);

            const mappedBracket = tournamentData.bracket ? mapBracket(tournamentData.bracket) : null;

            setTournament({ ...tournamentData, bracket: mappedBracket });
            setDiscipline(disciplineData?.discipline ?? "Discipline inconnue");
            setDomaine(domaineData?.domaine ?? "Domaine inconnu");
            setEtat(etatData?.etat ?? "État inconnu");
            setFormat(formatData?.format ?? "Format inconnu");

            if (teamsData?.length > 0) {
                setListRegistration(teamsData.map((t: { nomEquipe: any; }) => t.nomEquipe));
            }
        };

        loadData();
    }, [id.id]);

    useEffect(() => {
        if (!tournament) return;

        const now = new Date();
        setIsVisible(
            now >= new Date(tournament.dateDebutTournoi) &&
            now <= new Date(tournament.dateFinTournoi)
        );
    }, [tournament]);

    return (
        <Layout>
            <div className={styles.container}>
                {tournament ? (
                    <>
                        <div className={styles.infoContainer}>
                            <div>
                                <h1 className={styles.title}>{tournament.nom}</h1>
                                <p><strong>Discipline :</strong> {discipline}</p>
                                <p><strong>Domaine :</strong> {domaine}</p>
                                <p><strong>État :</strong> {etat}</p>
                                <p><strong>Format :</strong> {format}</p>
                                <p><strong>Date de début :</strong> {new Date(tournament.dateDebutTournoi).toLocaleDateString()}</p>
                                <p><strong>Date de fin :</strong> {new Date(tournament.dateFinTournoi).toLocaleDateString()}</p>
                                {isVisible ?
                                    <Button variant="contained" color="primary" onClick={handleOpenRegister} disabled={!user.id || user.role === "admin"}>
                                        S'inscrire au tournoi
                                    </Button> 
                                    :
                                    user?.role === "admin" ?
                                        <p className={styles.error}>Compte administrateur détecté. Veuillez créer un compte utilisateur pour vous inscrire à ce tournoi.</p> 
                                        : 
                                        <p className={styles.error}>Les inscriptions ne sont pas encore ouvertes pour ce tournoi.</p>
                                }
                                {(!user?.id) && <p className={styles.error}>Veuillez vous connecter pour vous inscrire à ce tournoi.</p>}
                            </div>
                            <div className={styles.listRegistration}>
                                <h2 className={styles.subtitle}>Inscriptions</h2>
                                <p>Nombre d'inscriptions : {listRegistration.length}</p>
                                {listRegistration.length > 0 ? (
                                    <Card className={styles.registrationCard}>
                                        <ul>
                                            {listRegistration.map((inscription, index) => (
                                                <li key={index}>{inscription}</li>
                                            ))}
                                        </ul>
                                    </Card>
                                ) : (
                                    <p>Aucune inscription pour le moment.</p>
                                )}
                            </div>
                            {user?.id === tournament.responsableId ? (
                                <div className={styles.btnDiv}>
                                    <Button variant="outlined" color="secondary" onClick={handleOpenUpdate}>
                                        Modifier
                                    </Button>
                                    <Button variant="outlined" color="secondary" onClick={handleOpenDelete}>
                                        Supprimer
                                    </Button>
                                </div>
                            ) : ""}
                        </div>
                        <div className={styles.arbreContainer}>
                            <h2 className={styles.subtitle}>Arbre du tournoi</h2>
                            {!tournament?.isBracketGenerated ? (
                                <>
                                    <Button variant="outlined" color="secondary" 
                                    disabled={listRegistration.length === 0}
                                    onClick={handleOpenGenerate}>
                                        Générer l'arbre du tournoi
                                    </Button>
                                    <p className={styles.info}>L'arbre du tournoi sera généré une fois que les inscriptions seront finies.</p>
                                </>
                            ) : (
                                <p className={styles.info}>L'arbre du tournoi a été généré.</p>
                            )}
                            {tournament?.isBracketGenerated && tournament.bracket ? (
                                <BracketView bracket={tournament.bracket} />
                            ) : (
                                <p>L'arbre du tournoi n'est pas encore généré.</p>
                            )}
                        </div>
                    </>
                ) : (
                    <p>Tournoi non trouvé.</p>
                )}
            </div>
            <ModalComponent open={open} handleClose={() => setOpen(false)} content={modalContent} />
        </Layout>
    );
}