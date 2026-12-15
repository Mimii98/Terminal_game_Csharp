using static System.Console;

static class Hilfsklasse
{
    public static int NewHunger;
    public static int NewEnergie;


    public static void Zeilenumbruch()
    {
        WriteLine();
        WriteLine();
    }
    public static void Status(Player player)
    {
        WriteLine("Hunger: {0}                      Energie: {1}",player.HungerWert, player.EnergieWert); 
    }

    public static void IsGameover(Player player)
    {
        if ((player.EnergieWert == 0) || (player.HungerWert == 0))  
        {
            
            WriteLine("Du bist gestorben");
            WriteLine("Tage überlebt: {0}", player.Day); 



        }

    }
    public static void Gewonnen()
    {
        
        
        WriteLine("""Du schlenders mit deiner Hose gerade die Stra0e lang, bist überglücklich und erleichtert, da hörst du ein lautes Hupen und.........""");
        System.Threading.Thread.Sleep(1000);
        WriteLine("Liegst auf einer gemütichen Couch in einem schönen Haus.");
        WriteLine("""Während du verwirrt durch die Gegend schaust, schaut dich deine Katze, die es sich auf deinem Bauch gemütlich gemacht hat verwundert an, und du hörst deine Frau dich fragen, ob du auch ein paar Pfandkuchen möchtest""");
        ReadKey();
        Hilfsklasse.Zeilenumbruch();
        WriteLine(" Langsam realisierst du, alles war nur ein Traum");

    }
    public static void Gefunden(Player player)
    {
        if (player.HatHose == true)
        {
           
            WriteLine("hier text einfügen");
        }

    }
}