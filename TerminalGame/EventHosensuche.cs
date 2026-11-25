
using static System.Console;




class EventHosenSuche
 {
    public List<int> Fälle = new();
    public Random rnd = new ();
    
    public void Hosensuche(Player player)
    {
        //erst wird ein Zufallscase ausgewählt:
        int wahl = rnd.Next(1,6);

        if (Fälle.Contains(wahl))
        {
            return;
        }

            //Dann wird der passende case ausgeführt
            switch(wahl)
            {
                case 1:
                        Clear();
                        WriteLine("""Du stromerst herum und durchsuchst ein paar Mülleimer, bis dir auffällt, dass du von einer Gruppe halbstarker Teenager umzingelt wirst. Du merkst schnell, dass sie ein Problem mit dir haben. Wird wohl an der fehlenden Hose liegen. Sie packen alle ihren mitgebrachten Baseballschläger aus und greifen dich an. Du hast keine Chance.""");
                        Hilfsklasse.Zeilenumbruch();
                        WriteLine("- 20 Energie");
                        WriteLine("");
                        Hilfsklasse.NewEnergie = player.EnergieWert - 20;
                        player.EnergieWert = Hilfsklasse.NewEnergie;
                        Hilfsklasse.Status(player);
                        Hilfsklasse.IsGameover(player);
                        WriteLine("{0}",player.Day);
                        player.HatHose = false;
                        Fälle.Add(1);
                        break;
                    

                    case 2:
                        
                            Clear();
                            WriteLine("""Du findest ein Stück Schokolade""");
                            Hilfsklasse.NewHunger = player.HungerWert + 5;
                            player.HungerWert = Hilfsklasse.NewHunger;
                            Hilfsklasse.Zeilenumbruch();
                            WriteLine("+ 5 Hunger");
                            Hilfsklasse.Status(player);
                            player.HatHose = false;
                            Fälle.Add(2);
                            break;
                        

                    case 3:
                            WriteLine("3");
                            Fälle.Add(3);
                            break;

                    case 4:
                        
                            WriteLine("4");
                            Fälle.Add(4);
                            break;
                        

                    case 5:
                        
                            WriteLine("5");
                            Fälle.Add(5);
                            break;
                            
                       

                    default:
                        WriteLine("Keine Fälle mehr übrig");
                        ReadKey();
                        break;

            
            
            





        }

    }   
}
   
    