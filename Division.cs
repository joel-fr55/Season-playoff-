//clase para crear la division
public class Division
{
    public String[] Lider = new String[6];                                              //variable los nombre de las primeras posicion
    public String[] BestPos = new String[6];                                            //variable los nombre de las segunda posicion
    public String[] Team = new String[26];                                              //variable las name de los team de la 1ra division

    public int[] WinD = new int[26];
    public int[] LosD = new int[26];
    public int[] CarD = new int[26];

    public int[] LiderWin = new int[6];                                                 //variable las Victorias de las primeras posicion
    public int[] LiderCa = new int[6];                                                 //variable las Carreras de las primeras posicion
    public int[] BestPosWin = new int[6];                                                //variable los Victorias de las segunda posicion
    public int[] BestPosCa = new int[6];                                                  //variable los Carreras de las segunda posicion

    public String CHA = " ";
    public int vac = 0;
    int valA, valB, var1 = 0, var2 = 1;
    int ciclo = 0;

    public void Asignacion(){                                                  //metodo para asignar los nombres de c/a team y division
        Team[0] = "A"; Team[1] = "B"; Team[2] = "C"; Team[3] = "D";
        Team[4] = "E"; Team[5] = "F"; Team[6] = "G"; Team[7] = "H";
        Team[8] = "I"; Team[9] = "J"; Team[10] = "K"; Team[11] = "L";
        Team[12] = "M"; Team[13] = "N"; Team[14] = "O"; Team[15] = "P"; Team[16] = "Q";
        Team[17] = "R"; Team[18] = "S"; Team[19] = "T"; Team[20] = "U"; Team[21] = "V";
        Team[22] = "W"; Team[23] = "X"; Team[24] = "Y"; Team[25] = "Z";

    }//fin del metodo Asignacion

    public void Ordenar1(){                                                  //metodos para ordenar los equipos por division 1,2,3 Y 6
        for (int sum = 1; sum <= 4; sum++)
        {
            valA = var1; valB = var2;
            for (int cont = 1; cont <= 3; cont++)
            {
                if (WinD[valA] < WinD[valB] || WinD[valA] == WinD[valB] && CarD[valA] < CarD[valB])
                {
                    CHA = Team[valA]; Team[valA] = Team[valB]; Team[valB] = CHA;
                    vac = WinD[valA]; WinD[valA] = WinD[valB]; WinD[valB] = vac;
                    vac = CarD[valA]; CarD[valA] = CarD[valB]; CarD[valB] = vac;
                }
                valA++; valB++;
            }
        }
    }//fin del metodo Ordenar1

    public void Ordenar2(){                                                  //metodos para ordenar los equipos por division 4 Y 5
        for (int sum = 1; sum <= 5; sum++)
        {
            valA = var1; valB = var2;
            for (int cont = 1; cont <= 4; cont++)
            {
                if (WinD[valA] < WinD[valB] || WinD[valA] == WinD[valB] && CarD[valA] < CarD[valB])
                {
                    CHA = Team[valA]; Team[valA] = Team[valB]; Team[valB] = CHA;
                    vac = WinD[valA]; WinD[valA] = WinD[valB]; WinD[valB] = vac;
                    vac = CarD[valA]; CarD[valA] = CarD[valB]; CarD[valB] = vac;
                }
                valA++; valB++;
            }
        }
    }//fin del metodo Ordenar2

    public void AsignacionLideres(){                            //metodos para asignar los valores de la primera y segunda posicion de c/a division
        Lider[0] = Team[0]; Lider[1] = Team[4]; Lider[2] = Team[8];
        Lider[3] = Team[12]; Lider[4] = Team[17]; Lider[5] = Team[22];

        LiderWin[0] = WinD[0]; LiderWin[1] = WinD[4]; LiderWin[2] = WinD[8];
        LiderWin[3] = WinD[12]; LiderWin[4] = WinD[17]; LiderWin[5] = WinD[22];

        LiderCa[0] = CarD[0]; LiderCa[1] = CarD[4]; LiderCa[2] = CarD[8];
        LiderCa[3] = CarD[12]; LiderCa[4] = CarD[17]; LiderCa[5] = CarD[22];
        //-------------------------------------------------------------------------------------------------------------------------------
        BestPos[0] = Team[1]; BestPos[1] = Team[5]; BestPos[2] = Team[9];
        BestPos[3] = Team[13]; BestPos[4] = Team[18]; BestPos[5] = Team[23];

        BestPosWin[0] = WinD[1]; BestPosWin[1] = WinD[5]; BestPosWin[2] = WinD[9];
        BestPosWin[3] = WinD[13]; BestPosWin[4] = WinD[18]; BestPosWin[5] = WinD[23];

        BestPosCa[0] = CarD[1]; BestPosCa[1] = CarD[5]; BestPosCa[2] = CarD[9];
        BestPosCa[3] = CarD[12]; BestPosCa[4] = CarD[17]; BestPosCa[5] = CarD[22];

    }//fin del metodo AsignacionLideres

    public void OrdenarLideres(){                                            //metodos para ordenar los lideres y 2da posision de c/a division
        for (int sum = 1; sum <= 6; sum++)
        {
            valA = var1; valB = var2;
            for (int cont = 1; cont <= 5; cont++)
            {
                if (LiderWin[valA] < LiderWin[valB] || LiderWin[valA] == LiderWin[valB] && LiderCa[valA] < LiderCa[valB])
                {
                    CHA = Lider[valA]; Lider[valA] = Lider[valB]; Lider[valB] = CHA;
                    vac = LiderWin[valA]; LiderWin[valA] = LiderWin[valB]; LiderWin[valB] = vac;
                    vac = LiderCa[valA]; LiderCa[valA] = LiderCa[valB]; LiderCa[valB] = vac;
                }
                valA++; valB++;
            }
        }
        //------------------------------------------------------------------------------------------------------------------------------------------
        CHA = " "; vac = 0; var1 = 0; var2 = 1; valA = 0; valB = 1;
        for (int sum = 1; sum <= 6; sum++)
        {
            valA = var1; valB = var2;
            for (int cont = 1; cont <= 5; cont++)
            {
                if (BestPosWin[valA] < BestPosWin[valB] || BestPosWin[valA] == BestPosWin[valB] && BestPosCa[valA] < BestPosCa[valB])
                {
                    CHA = BestPos[valA]; BestPos[valA] = BestPos[valB]; BestPos[valB] = CHA;
                    vac = BestPosWin[valA]; BestPosWin[valA] = BestPosWin[valB]; BestPosWin[valB] = vac;
                    vac = BestPosCa[valA]; BestPosCa[valA] = BestPosCa[valB]; BestPosCa[valB] = vac;
                }
                valA++; valB++;
            }
        }
    }//fin del metodo OrdenarLideres

    public void Ordenando(){                                                  //metodos para ordenar los equipos por divisiones en ORDEN
        var1 = 0; var2 = 1; Ordenar1();                                                  //DIV1
        var1 = 4; var2 = 5; Ordenar1();                                                  //DIV2
        var1 = 8; var2 = 9; Ordenar1();                                                  //DIV3
        var1 = 12; var2 = 13; Ordenar2();                                                //DIV4
        var1 = 17; var2 = 18; Ordenar2();                                                //DIV5
        var1 = 22; var2 = 23; Ordenar1();                                                //DIV6

        CHA = " "; vac = 0; var1 = 0; var2 = 1; valA = 0; valB = 1;

        AsignacionLideres();
        OrdenarLideres();

    }//fin del metodo Ordenando

    public void MostrarDivision(){                                            //metodos para mostrar tabla de las divisiones
        Console.WriteLine("\t       LAS DIVISIONES");
        Console.WriteLine("Division I\t" + "Division II\t" + "Division III");
        Console.WriteLine(Team[0] + ": " + WinD[0] + "W-" + LosD[0] + "L " + CarD[0] + "C\t" + Team[4] + ": " + WinD[4] + "W-" + CarD[4] + "C\t" + Team[8] + ": " + WinD[8] + "W-" + LosD[8] + "L " + CarD[8] + "C");
        Console.WriteLine(Team[1] + ": " + WinD[1] + "W-" + LosD[1] + "L " + CarD[1] + "C\t" + Team[5] + ": " + WinD[5] + "W-" + CarD[5] + "C\t" + Team[9] + ": " + WinD[9] + "W-" + LosD[9] + "L " + CarD[9] + "C");
        Console.WriteLine(Team[2] + ": " + WinD[2] + "W-" + LosD[2] + "L " + CarD[2] + "C\t" + Team[6] + ": " + WinD[6] + "W-" + CarD[6] + "C\t" + Team[10] + ": " + WinD[10] + "W-" + LosD[10] + "L " + CarD[10] + "C");
        Console.WriteLine(Team[3] + ": " + WinD[3] + "W-" + LosD[3] + "L " + CarD[3] + "C\t" + Team[7] + ": " + WinD[7] + "W-" + CarD[7] + "C\t" + Team[11] + ": " + WinD[11] + "W-" + LosD[11] + "L " + CarD[11] + "C");
        Console.WriteLine(" ");

        Console.WriteLine("Division IV\t" + "Division V\t" + "Division VI");
        Console.WriteLine(Team[12] + ": " + WinD[12] + "W-" + LosD[12] + "L " + CarD[12] + "C\t" + Team[17] + ": " + WinD[17] + "W-" + CarD[17] + "C\t" + Team[22] + ": " + WinD[22] + "W-" + LosD[22] + "L " + CarD[22] + "C");
        Console.WriteLine(Team[13] + ": " + WinD[13] + "W-" + LosD[13] + "L " + CarD[13] + "C\t" + Team[18] + ": " + WinD[18] + "W-" + CarD[18] + "C\t" + Team[23] + ": " + WinD[23] + "W-" + LosD[23] + "L " + CarD[23] + "C");
        Console.WriteLine(Team[14] + ": " + WinD[14] + "W-" + LosD[14] + "L " + CarD[14] + "C\t" + Team[19] + ": " + WinD[19] + "W-" + CarD[19] + "C\t" + Team[24] + ": " + WinD[24] + "W-" + LosD[24] + "L " + CarD[24] + "C");
        Console.WriteLine(Team[15] + ": " + WinD[15] + "W-" + LosD[15] + "L " + CarD[15] + "C\t" + Team[20] + ": " + WinD[20] + "W-" + CarD[20] + "C\t" + Team[25] + ": " + WinD[25] + "W-" + LosD[25] + "L " + CarD[25] + "C");
        Console.WriteLine(Team[16] + ": " + WinD[16] + "W-" + LosD[16] + "L " + CarD[16] + "C\t" + Team[21] + ": " + WinD[21] + "W-" + CarD[21] + "C");
        Console.WriteLine(" ");
    }//fin del metodo MostrarDivision

    public void MostrarDivision2(){                                            //metodos para mostrar los equipos por divisiones eliminando
        Console.WriteLine("\t\t DIVISION");
        Console.WriteLine("Division I\t" + "Division II\t" + "Division III");
        Console.WriteLine(Team[1] + ": " + WinD[1] + "W-" + LosD[1] + "L " + CarD[1] + "C\t" + Team[5] + ": " + WinD[5] + "W-" + LosD[5] + "L " + CarD[5] + "C\t" + Team[9] + ": " + WinD[9] + "W-" + LosD[9] + "L " + CarD[9] + "C");
        Console.WriteLine(Team[2] + ": " + WinD[2] + "W-" + LosD[2] + "L " + CarD[2] + "C\t" + Team[6] + ": " + WinD[6] + "W-" + LosD[6] + "L " + CarD[6] + "C\t" + Team[10] + ": " + WinD[10] + "W-" + LosD[10] + "L " + CarD[10] + "C");
        Console.WriteLine(Team[3] + ": " + WinD[3] + "W-" + LosD[3] + "L " + CarD[3] + "C\t" + Team[7] + ": " + WinD[7] + "W-" + LosD[7] + "L " + CarD[7] + "C\t" + Team[11] + ": " + WinD[11] + "W-" + LosD[11] + "L " + CarD[11] + "C");
        Console.WriteLine(" ");

        Console.WriteLine("Division IV\t" + "Division V\t" + "Division VI");
        Console.WriteLine(Team[13] + ": " + WinD[13] + "W-" + LosD[13] + "L " + CarD[13] + "C\t" + Team[18] + ": " + WinD[18] + "W-" + LosD[18] + "L " + CarD[18] + "C\t" + Team[23] + ": " + WinD[23] + "W-" + LosD[23] + "L " + CarD[23] + "C");
        Console.WriteLine(Team[14] + ": " + WinD[14] + "W-" + LosD[14] + "L " + CarD[14] + "C\t" + Team[19] + ": " + WinD[19] + "W-" + LosD[19] + "L " + CarD[19] + "C\t" + Team[24] + ": " + WinD[24] + "W-" + LosD[24] + "L " + CarD[24] + "C");
        Console.WriteLine(Team[15] + ": " + WinD[15] + "W-" + LosD[15] + "L " + CarD[15] + "C\t" + Team[20] + ": " + WinD[20] + "W-" + LosD[20] + "L " + CarD[20] + "C\t" + Team[25] + ": " + WinD[25] + "W-" + LosD[25] + "L " + CarD[25] + "C");
        Console.WriteLine(Team[16] + ": " + WinD[16] + "W-" + LosD[16] + "L " + CarD[16] + "C\t" + Team[21] + ": " + WinD[21] + "W-" + LosD[21] + "L " + CarD[21] + "C");
        Console.WriteLine(" ");
    }//fin del metodo MostrarDivision

    public void Lideres(){                                                      //metodos para mostrar los lideres de c/a division
        Console.WriteLine("Los Lideres Son:\t");
        Console.Write("1ra: " + Lider[0] + "  2da: " + Lider[1]);
        Console.WriteLine("\n3ra: " + Lider[2] + "\n4ta: " + Lider[3] + "\n5ta: " + Lider[4] + "\n6ta: " + Lider[5]);

        Console.Write("1 Best: " + BestPos[0]);
        Console.WriteLine("\t2 Best: " + BestPos[1]);

    }//fin del metodo Lideres

    public void Mostrar(){                                                      //metodos para mostrar los metodos en orden
        Asignacion();
        //MostrarDivision(); Console.ReadKey();

        Ordenando();
        MostrarDivision(); Console.ReadKey();
        MostrarDivision2(); Console.ReadKey();
        Lideres();
    }//fin de la clase Mostrar
    
}
