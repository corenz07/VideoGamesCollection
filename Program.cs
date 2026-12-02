namespace VideoGamesCollection;
/*
    CONSIGNES
    Créer deux tableaux :
        1. gameTitles
        2. minutesPlayed
        
        Le premier tableau stocke 5 noms de jeux vidéos
        Le deuxième tableau stocke un nombre entier de minutes passées pour chaque jeu
        
    Grâce au principe des tableaux parallèles, afficher chaque jeu avec sa durée passée dessus
*/
class Program
{
    static void Main(string[] args)
    {
        string[] gameTitles = { "Elden Ring", "Deadlock", "Apex Legends", "Sea of Thieves", "Satisfactory" };
        int[] minutesPlayed = { 12600, 5700, 6624, 5088, 2412 };
        for (int i = 0; i < gameTitles.Length; i++)
        {
            Console.WriteLine((i+1) + ". " + gameTitles[i] + " : " + minutesPlayed[i] + " minutes"+"\n");
        }
    }
}