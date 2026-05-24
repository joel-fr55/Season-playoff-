//clase Organizar
public class Organizar
{
    public String[] equipo = new String[14];                                                  //nombre de los equipo
    public int[] win = new int[14];                                                          //victorias de los equipo
    public int[] care = new int[14];                                                        //carreras de los equipos
    public int num = 0;                                                                     //contador de equipo
    
    public void Entrada(){                                                                  //Metodo para Organizar los Team por Entrada
        Console.WriteLine("\nAhora Ordena los Equipos");
        
        for (int cont = 0; cont <= 13; cont++)                                             //agregar bucle for
        {
            num = num + 1;
            Console.Write("Equipo " + num + ":");
            string entrada = Console.ReadLine();
            equipo[cont] = entrada;
        }
    }//fin del metodo Entrada

    public void Mostrar(){                                      //Metodo para mostrar las variables en Orden
    Console.WriteLine("\nPOSICIONES:");
        for (int sum = 0; sum <= 13; sum++)                     //BUCLE for
        {
            Console.WriteLine(equipo[sum] + ": " + win[sum] + "W " + care[sum] + "C");
        }
    }//fin del metodo Mostrar

}//fin de la clase Organizar