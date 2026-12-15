 using static System.Console;

class Gameloop
{
// Eigenschaften
int Ergebnis {get; set;}

// Obejekte 
public Player player = new();// Spielerobjekt erstellt // Neue Schreibweise
public EventEssensuchen suche = new();
public EventHosenSuche hose = new();
public EventSchlafen schlafen = new();

//Methoden
 public void Intro() // Die Einleitung ins Spiel
    {
        // Einleitung
        Clear();
        WriteLine("... Loading");
        System.Threading.Thread.Sleep(2000); 
        WriteLine("""Du wachst in einer dunklen Gasse auf. Dein Kopf dröhnt und die Erinnerungen von letzter Nacht kommen dir wieder in den Kopf. Du siehst deine Frau wie sie dich anschreit und Gegenstände nach dir wirft. Sie beschuldigt dich, dass sie fremdgehen musste, weil du ein Versager und Idiot bist, der nichts hinbekommt.""");
        System.Threading.Thread.Sleep(1000);
        WriteLine();
        WriteLine("Nun sitzt du da auf dem Boden, im Nassen wie ein Opfer und überhaupt.... wo ist deine Hose. ");
        ReadKey();
        Hilfsklasse.Zeilenumbruch();
        player.HungerWert = 50;
        player.EnergieWert = 50;
        Auswahl(player);
        
    }


    public void Auswahl(Player player)
    {
        while (true)
        {   
            ReadKey();
            Clear();
            WriteLine("Tag {0}",player.Day);
            Hilfsklasse.Status(player);
            WriteLine("");
            Hilfsklasse.Zeilenumbruch();
            WriteLine("Hosensuche(1)");
            WriteLine("-15 Hunger -25 Energie");
            WriteLine();
            WriteLine("Essen suchen(2)");
            WriteLine("-15 Hunger -25 Energie");
            WriteLine();
            WriteLine("Schlafen(3)");
            WriteLine("-20 Hunger -5 Energie");
            WriteLine();
            WriteLine("***WÄHLE AUS***");          
            string? userpick = ReadLine();
        
            
                if (int.TryParse(userpick, out int pick))
                {

                    switch(pick)
                    {
                    case (1):
                            hose.Hosensuche(player);
                            Hilfsklasse.NewEnergie = player.EnergieWert - 25;
                            player.EnergieWert = Hilfsklasse.NewEnergie;

                            Hilfsklasse.NewHunger = player.HungerWert - 15;
                            player.HungerWert = Hilfsklasse.NewHunger;
                            break;

                    case (2):
                            suche.EssenSuchen(player);
                            Hilfsklasse.NewEnergie = player.EnergieWert - 15;
                            player.EnergieWert = Hilfsklasse.NewEnergie;

                            Hilfsklasse.NewHunger = player.HungerWert - 5;
                            player.HungerWert = Hilfsklasse.NewHunger;
                            break;
                        
                    case (3):
                            schlafen.Schlafen(player);
                            Hilfsklasse.NewEnergie = player.EnergieWert - 5;
                            player.EnergieWert = Hilfsklasse.NewEnergie;

                            Hilfsklasse.NewHunger = player.HungerWert - 25;
                            player.HungerWert = Hilfsklasse.NewHunger;
                            break;


                    }
                    
                    
                    
                
                
                }
                
        }
        
        
    }


}