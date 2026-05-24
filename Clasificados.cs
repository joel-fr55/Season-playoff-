//clase Clasificados
public class Clasificados
{
    public String[] Equipos = new String[20];                                              //variable las name de los team 
    public int[] Victorias = new int[20];                                                  //variable las Winner de los team 
    public int[] Carreras = new int[20];                                                   //variable las Carrer de los team 
    public String[] Lideres = new String[6];                                               //variable las name de los Lideres de c/a Divicion
    public String CHA = " ";
    public int vac = 0;
    public int valA, valB, var1 =2, var2 = 3;
    public String[] NombrePos = new String[20];                                           //variable para los nombres de las posiciones

    public void Ordenar(){                                            //metodos ordenar los 20 equipos de mayor a menor
        for (int sum = 2; sum <= 19; sum++)
        {
            valA = var1; valB = var2;
            for (int cont = 2; cont <= 18; cont++)
            {
                if (Victorias[valA] < Victorias[valB] || Victorias[valA] == Victorias[valB] && Carreras[valA] < Carreras[valB])
                {
                    CHA = Equipos[valA]; Equipos[valA] = Equipos[valB]; Equipos[valB] = CHA;
                    vac = Victorias[valA]; Victorias[valA] = Victorias[valB]; Victorias[valB] = vac;
                    vac = Carreras[valA]; Carreras[valA] = Carreras[valB]; Carreras[valB] = vac;
                }
                valA++; valB++;
            }
        }
    }//fin del metodo Ordenar

    public void AsigNomPosi(){
        NombrePos[0] = " 1ro: "; NombrePos[1] = " 2ro: "; NombrePos[2] = " 3ro: "; NombrePos[3] = " 4to: "; NombrePos[4] = " 5to: ";
        NombrePos[5] = " 6to: "; NombrePos[6] = " 7mo: "; NombrePos[7] = " 8vo: "; NombrePos[8] = " 9no: "; NombrePos[9] = "10mo: ";
        NombrePos[10] = "10mo: "; NombrePos[11] = " 9no: "; NombrePos[12] = " 8vo: "; NombrePos[13] = " 7mo: "; NombrePos[14] = " 6to: ";
        NombrePos[15] = " 5to: "; NombrePos[16] = " 4to: "; NombrePos[17] = " 3ro: "; NombrePos[18] = " 2ro: "; NombrePos[19] = " 1ro: ";
    }

    public void MostrarOrdenados()
    {                                            //metodos mostrar los clasificados y eliminados
        Console.WriteLine("Los Clasificados:\t\tLos Eliminados:");
        /*var1 = 10;
        for (int cont = 0; cont <= 9; cont++){
            Console.WriteLine(NombrePos[cont] + Equipos[cont] + ": " + Victorias[cont] + "W-" + Carreras[cont] + "C\t\t" + NombrePos[var1] + Equipos[var1] + ": " + Victorias[var1] + "W-" + Carreras[var1] + "C");
            var1++;
        }*/
        Console.WriteLine(NombrePos[0] + Equipos[0] + ": " + Victorias[0] + "W-" + Carreras[0] + "C\t\t" + NombrePos[10] + Equipos[10] + ": " + Victorias[10] + "W-" + Carreras[10] + "C");
        Console.WriteLine(NombrePos[1] + Equipos[1] + ": " + Victorias[1] + "W-" + Carreras[1] + "C\t\t" + NombrePos[11] + Equipos[11] + ": " + Victorias[11] + "W-" + Carreras[11] + "C");
        Console.WriteLine(NombrePos[2] + Equipos[2] + ": " + Victorias[2] + "W-" + Carreras[2] + "C\t\t" + NombrePos[12] + Equipos[12] + ": " + Victorias[12] + "W-" + Carreras[12] + "C");
        Console.WriteLine(NombrePos[3] + Equipos[3] + ": " + Victorias[3] + "W-" + Carreras[3] + "C\t\t" + NombrePos[13] + Equipos[13] + ": " + Victorias[13] + "W-" + Carreras[13] + "C");
        Console.WriteLine(NombrePos[4] + Equipos[4] + ": " + Victorias[4] + "W-" + Carreras[4] + "C\t\t" + NombrePos[14] + Equipos[14] + ": " + Victorias[14] + "W-" + Carreras[14] + "C");
        Console.WriteLine(NombrePos[5] + Equipos[5] + ": " + Victorias[5] + "W-" + Carreras[5] + "C\t\t" + NombrePos[15] + Equipos[15] + ": " + Victorias[15] + "W-" + Carreras[15] + "C");
        Console.WriteLine(NombrePos[6] + Equipos[6] + ": " + Victorias[6] + "W-" + Carreras[6] + "C\t\t" + NombrePos[16] + Equipos[16] + ": " + Victorias[16] + "W-" + Carreras[16] + "C");
        Console.WriteLine(NombrePos[7] + Equipos[7] + ": " + Victorias[7] + "W-" + Carreras[7] + "C\t\t" + NombrePos[17] + Equipos[17] + ": " + Victorias[17] + "W-" + Carreras[17] + "C");
        Console.WriteLine(NombrePos[8] + Equipos[8] + ": " + Victorias[8] + "W-" + Carreras[8] + "C\t\t" + NombrePos[18] + Equipos[18] + ": " + Victorias[18] + "W-" + Carreras[18] + "C");
        Console.WriteLine(NombrePos[9] + Equipos[9] + ": " + Victorias[9] + "W-" + Carreras[9] + "C\t\t" + NombrePos[19] + Equipos[19] + ": " + Victorias[19] + "W-" + Carreras[19] + "C");
  
    }//fin del metodo Mostrar

    public void Mostrar(){                                                      //metodos para mostrar los metodos en orden
        Ordenar();
        AsigNomPosi();
        MostrarOrdenados();
    }//fin del metodo Mostrar

}//fin de la clase Clasificados