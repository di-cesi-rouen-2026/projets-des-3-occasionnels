
int j1Id = 1;
string j1Nom = "Mbappe", j1Prenom = "Kylian", j1Role = "Attaquant";
int j1Age = 25, j1Ref = 88, j1Str = 75, j1Com = 70, j1End = 92;
bool j1Actif = true;


int j2Id = 2;
string j2Nom = "Courtois", j2Prenom = "Thibaut", j2Role = "Gardien";
int j2Age = 32, j2Ref = 91, j2Str = 78, j2Com = 80, j2End = 72;
bool j2Actif = true;


int j3Id = 3;
string j3Nom = "Van Dijk", j3Prenom = "Virgil", j3Role = "Defenseur";
int j3Age = 33, j3Ref = 76, j3Str = 89, j3Com = 86, j3End = 85;
bool j3Actif = true;


int j4Id = 4;
string j4Nom = "", j4Prenom = "", j4Role = "";
int j4Age = 0, j4Ref = 0, j4Str = 0, j4Com = 0, j4End = 0;
bool j4Actif = false;

string choix = "";

while (choix != "0")
{
    Console.WriteLine();
    Console.WriteLine("MENU");
    Console.WriteLine("1. Afficher les joueurs");
    Console.WriteLine("2. Ajouter un joueur");
    Console.WriteLine("3. Modifier un joueur");
    Console.WriteLine("4. Supprimer un joueur");
    Console.WriteLine("5. Verifier les roles d'un joueur");
    Console.WriteLine("0. Quitter");
    Console.Write("Votre choix : ");
    choix = Console.ReadLine();
    Console.WriteLine();

    switch (choix)
    {
        case "1":
            Console.WriteLine("LISTE DES JOUEURS");
            Console.WriteLine();
            if (!j1Actif && !j2Actif && !j3Actif && !j4Actif)
                Console.WriteLine("Aucun joueur dans l'equipe.");

            if (j1Actif)
                Console.WriteLine($"ID {j1Id} : {j1Prenom} {j1Nom} ({j1Age} ans) - {j1Role} | Moy: {(j1Ref + j1Str + j1Com + j1End) / 4.0:F1} (Ref:{j1Ref}, Str:{j1Str}, Com:{j1Com}, End:{j1End})");
            if (j2Actif)
                Console.WriteLine($"ID {j2Id} : {j2Prenom} {j2Nom} ({j2Age} ans) - {j2Role} | Moy: {(j2Ref + j2Str + j2Com + j2End) / 4.0:F1} (Ref:{j2Ref}, Str:{j2Str}, Com:{j2Com}, End:{j2End})");
            if (j3Actif)
                Console.WriteLine($"ID {j3Id} : {j3Prenom} {j3Nom} ({j3Age} ans) - {j3Role} | Moy: {(j3Ref + j3Str + j3Com + j3End) / 4.0:F1} (Ref:{j3Ref}, Str:{j3Str}, Com:{j3Com}, End:{j3End})");
            if (j4Actif)
                Console.WriteLine($"ID {j4Id} : {j4Prenom} {j4Nom} ({j4Age} ans) - {j4Role} | Moy: {(j4Ref + j4Str + j4Com + j4End) / 4.0:F1} (Ref:{j4Ref}, Str:{j4Str}, Com:{j4Com}, End:{j4End})");
            break;

        case "2":
            if (j1Actif && j2Actif && j3Actif && j4Actif)
            {
                Console.WriteLine("Equipe complete (4 joueurs maximum).");
                break;
            }

            Console.WriteLine("AJOUT D'UN JOUEUR");
            Console.Write("Nom : ");
            string newNom = Console.ReadLine();
            Console.Write("Prenom : ");
            string newPrenom = Console.ReadLine();

            int newAge = 0;
            Console.Write("Age : ");
            while (!int.TryParse(Console.ReadLine(), out newAge) || newAge <= 0)
                Console.Write("Saisie invalide. Age : ");

            int newRef = 0;
            Console.Write("Reflexes (0-100) : ");
            while (!int.TryParse(Console.ReadLine(), out newRef) || newRef < 0 || newRef > 100)
                Console.Write("Entrez un nombre entre 0 et 100 : ");

            int newStr = 0;
            Console.Write("Strategie (0-100) : ");
            while (!int.TryParse(Console.ReadLine(), out newStr) || newStr < 0 || newStr > 100)
                Console.Write("Entrez un nombre entre 0 et 100 : ");

            int newCom = 0;
            Console.Write("Communication (0-100) : ");
            while (!int.TryParse(Console.ReadLine(), out newCom) || newCom < 0 || newCom > 100)
                Console.Write("Entrez un nombre entre 0 et 100 : ");

            int newEnd = 0;
            Console.Write("Endurance (0-100) : ");
            while (!int.TryParse(Console.ReadLine(), out newEnd) || newEnd < 0 || newEnd > 100)
                Console.Write("Entrez un nombre entre 0 et 100 : ");

            Console.Write("Role : ");
            string newRole = Console.ReadLine();

            if (!j1Actif)
            {
                j1Nom = newNom; j1Prenom = newPrenom; j1Age = newAge; j1Role = newRole;
                j1Ref = newRef; j1Str = newStr; j1Com = newCom; j1End = newEnd;
                j1Actif = true;
                Console.WriteLine("Joueur ajoute avec l'ID 1 !");
            }
            else if (!j2Actif)
            {
                j2Nom = newNom; j2Prenom = newPrenom; j2Age = newAge; j2Role = newRole;
                j2Ref = newRef; j2Str = newStr; j2Com = newCom; j2End = newEnd;
                j2Actif = true;
                Console.WriteLine("Joueur ajoute avec l'ID 2 !");
            }
            else if (!j3Actif)
            {
                j3Nom = newNom; j3Prenom = newPrenom; j3Age = newAge; j3Role = newRole;
                j3Ref = newRef; j3Str = newStr; j3Com = newCom; j3End = newEnd;
                j3Actif = true;
                Console.WriteLine("Joueur ajoute avec l'ID 3 !");
            }
            else
            {
                j4Nom = newNom; j4Prenom = newPrenom; j4Age = newAge; j4Role = newRole;
                j4Ref = newRef; j4Str = newStr; j4Com = newCom; j4End = newEnd;
                j4Actif = true;
                Console.WriteLine("Joueur ajoute avec l'ID 4 !");
            }
            break;

        case "3":
            Console.Write("ID du joueur a modifier (1 a 4) : ");
            string idModif = Console.ReadLine();

            if ((idModif == "1" && j1Actif) || (idModif == "2" && j2Actif) || (idModif == "3" && j3Actif) || (idModif == "4" && j4Actif))
            {
                string tmpNom = idModif == "1" ? j1Nom : idModif == "2" ? j2Nom : idModif == "3" ? j3Nom : j4Nom;
                string tmpPrenom = idModif == "1" ? j1Prenom : idModif == "2" ? j2Prenom : idModif == "3" ? j3Prenom : j4Prenom;
                int tmpAge = idModif == "1" ? j1Age : idModif == "2" ? j2Age : idModif == "3" ? j3Age : j4Age;
                string tmpRole = idModif == "1" ? j1Role : idModif == "2" ? j2Role : idModif == "3" ? j3Role : j4Role;

                Console.Write($"Nouveau nom ({tmpNom}) : ");
                string n = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(n)) tmpNom = n;

                Console.Write($"Nouveau prenom ({tmpPrenom}) : ");
                string p = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(p)) tmpPrenom = p;

                Console.Write($"Nouvel age (Entree pour garder {tmpAge}) : ");
                string saisieAge = Console.ReadLine();
                if (int.TryParse(saisieAge, out int a) && a > 0) tmpAge = a;

                Console.Write($"Nouveau role ({tmpRole}) : ");
                string r = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(r)) tmpRole = r;

                if (idModif == "1") { j1Nom = tmpNom; j1Prenom = tmpPrenom; j1Age = tmpAge; j1Role = tmpRole; }
                else if (idModif == "2") { j2Nom = tmpNom; j2Prenom = tmpPrenom; j2Age = tmpAge; j2Role = tmpRole; }
                else if (idModif == "3") { j3Nom = tmpNom; j3Prenom = tmpPrenom; j3Age = tmpAge; j3Role = tmpRole; }
                else { j4Nom = tmpNom; j4Prenom = tmpPrenom; j4Age = tmpAge; j4Role = tmpRole; }

                Console.WriteLine($"Joueur {idModif} modifie !");
            }
            else
            {
                Console.WriteLine("Joueur introuvable !");
            }
            break;

        case "4":
            Console.Write("ID du joueur a supprimer (1 a 4) : ");
            string idSup = Console.ReadLine();

            if (idSup == "1" && j1Actif) { j1Actif = false; Console.WriteLine("Joueur 1 supprime !"); }
            else if (idSup == "2" && j2Actif) { j2Actif = false; Console.WriteLine("Joueur 2 supprime !"); }
            else if (idSup == "3" && j3Actif) { j3Actif = false; Console.WriteLine("Joueur 3 supprime !"); }
            else if (idSup == "4" && j4Actif) { j4Actif = false; Console.WriteLine("Joueur 4 supprime !"); }
            else Console.WriteLine("Joueur introuvable !");
            break;

        case "5":
            Console.Write("ID du joueur a verifier (1 a 4) : ");
            string idVerif = Console.ReadLine();

            int refT = 0, strT = 0, comT = 0, endT = 0;
            string nomT = "";
            bool trouve = true;

            if (idVerif == "1" && j1Actif) { refT = j1Ref; strT = j1Str; comT = j1Com; endT = j1End; nomT = $"{j1Prenom} {j1Nom}"; }
            else if (idVerif == "2" && j2Actif) { refT = j2Ref; strT = j2Str; comT = j2Com; endT = j2End; nomT = $"{j2Prenom} {j2Nom}"; }
            else if (idVerif == "3" && j3Actif) { refT = j3Ref; strT = j3Str; comT = j3Com; endT = j3End; nomT = $"{j3Prenom} {j3Nom}"; }
            else if (idVerif == "4" && j4Actif) { refT = j4Ref; strT = j4Str; comT = j4Com; endT = j4End; nomT = $"{j4Prenom} {j4Nom}"; }
            else trouve = false;

            if (!trouve)
            {
                Console.WriteLine("Joueur introuvable !");
            }
            else
            {
                Console.WriteLine($"Analyse pour {nomT} :");
                Console.WriteLine($"Gardien   : {(refT >= 85 && strT >= 70 && comT >= 75 && endT < 80 ? "OUI" : "NON")}");
                Console.WriteLine($"Defenseur : {(refT >= 70 && strT >= 85 && comT >= 80 && endT >= 80 ? "OUI" : "NON")}");
                Console.WriteLine($"Milieu    : {(refT >= 80 && strT >= 80 && comT >= 80 && endT >= 85 ? "OUI" : "NON")}");
                Console.WriteLine($"Ailier    : {(refT >= 85 && strT >= 70 && comT >= 65 && endT >= 88 ? "OUI" : "NON")}");
                Console.WriteLine($"Attaquant : {(refT >= 85 && strT >= 75 && comT >= 65 && endT >= 85 ? "OUI" : "NON")}");
            }
            break;

        case "0":
            Console.WriteLine("Au revoir !");
            break;

        default:
            Console.WriteLine("Choix invalide.");
            break;
    }

    if (choix != "0")
    {
        Console.WriteLine();
        Console.Write("Appuyez sur Entree pour revenir au menu...");
        Console.ReadLine();
    }
}