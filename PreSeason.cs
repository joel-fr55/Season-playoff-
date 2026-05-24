//esta clase se encarga de emparezar y jugar la Preseason
public class PreSeason
{
    public String[] equipo = new String[14];                                                  //nombre de los equipo
    public int Eq1, Eq2, Eq3, Eq4, Eq5, Eq6, Eq7, Eq8, Eq9, Eq10, Eq11, Eq12, Eq13, Eq14;    //variables para las carreras
    public int[] win = new int[14];                                                          //variables para las victorias
    public int[] care = new int[14];                                                        //variables carreras

    public int cont = 7;  
    public void Contar(){                                                    //metodo para contar las carreras
        Random numerosAleatorios = new Random();
        do { Eq1 = numerosAleatorios.Next(0, 10); Eq2 = numerosAleatorios.Next(0, 10); } while (Eq1 == Eq2);//contar GAME 1
        do { Eq3 = numerosAleatorios.Next(0, 10); Eq4 = numerosAleatorios.Next(0, 10); } while (Eq3 == Eq4);//contar GAME 2
        do { Eq5 = numerosAleatorios.Next(0, 10); Eq6 = numerosAleatorios.Next(0, 10); } while (Eq5 == Eq6);//contar GAME 3  
        do { Eq7 = numerosAleatorios.Next(0, 10); Eq8 = numerosAleatorios.Next(0, 10); } while (Eq7 == Eq8);//contar GAME 4
        do { Eq9 = numerosAleatorios.Next(0, 10); Eq10 = numerosAleatorios.Next(0, 10); } while (Eq9 == Eq10);//contar GAME 5
        do { Eq11 = numerosAleatorios.Next(0, 10); Eq12 = numerosAleatorios.Next(0, 10); } while (Eq11 == Eq12);//contar GAME 6
        do { Eq13 = numerosAleatorios.Next(0, 10); Eq14 = numerosAleatorios.Next(0, 10); } while (Eq13 == Eq14);//contar GAME 7
    }//fin del metodo Contar

    public void Versus(){                                      //Metodo para colocar los versus de la liga 2 y 3
        Console.WriteLine("\nVersus:");
        Console.WriteLine("" + equipo[0] + " VS " + equipo[13]);
        Console.WriteLine(equipo[1] + " VS " + equipo[12]);
        Console.WriteLine(equipo[2] + " VS " + equipo[11]);
        Console.WriteLine(equipo[3] + " VS " + equipo[10]);
        Console.WriteLine(equipo[4] + " VS " + equipo[9]);
        Console.WriteLine(equipo[5] + " VS " + equipo[8]);
        Console.WriteLine(equipo[6] + " VS " + equipo[7] + "\n");
    }//fin del metodo Versus
    
    public void Game(){                                      //Metodo mostrar las tablas de c/a partido
        Console.WriteLine("PreSeason:");
        Console.Write(equipo[0] + ":" + Eq1 + " VS " + equipo[13] + ":" + Eq2 + "\t");
        Console.Write(equipo[1] + ":" + Eq3 + " VS " + equipo[12] + ":" + Eq4 + "\t");
        Console.WriteLine(equipo[2] + ":" + Eq5 + " VS " + equipo[11] + ":" + Eq6 + "\t");
        Console.Write(equipo[3] + ":" + Eq7 + " VS " + equipo[10] + ":" + Eq8 + "\t");
        Console.Write(equipo[4] + ":" + Eq9 + " VS " + equipo[9] + ":" + Eq10 + "\t");
        Console.Write(equipo[5] + ":" + Eq11 + " VS " + equipo[8] + ":" + Eq12 + "\t");
        Console.WriteLine(equipo[6] + ":" + Eq13 + " VS " + equipo[7] + ":" + Eq14 + "\t");
    }//fin del metodo Game

    //PONER EL METODO CONTAR
    public void Conteo(){                                                    //se cuentan las carreras
        //aqui se cuentas las victorias de C/U
        if (Eq1 >= Eq2)  {            win[0] = win[0] + 1;}        else { win[13] = win[13] + 1; }
        if (Eq3 >= Eq4) {            win[1] = win[1] + 1; }        else {            win[12] = win[12] + 1; }
        if (Eq5 >= Eq6) {            win[2] = win[2] + 1; }        else {            win[11] = win[11] + 1; }
        if (Eq7 >= Eq8) {            win[3] = win[3] + 1; }        else {            win[10] = win[10] + 1; }
        if (Eq9 >= Eq10) {            win[4] = win[4] + 1; }        else {            win[9] = win[9] + 1; }
        if (Eq11 >= Eq12) {            win[5] = win[5] + 1; }        else {            win[8] = win[8] + 1; }
        if (Eq13 >= Eq14) {            win[6] = win[6] + 1; }        else {            win[7] = win[7] + 1; }
        //aqui se cuentas las carreras de C/U
        care[0] = care[0] + Eq1;        care[13] = care[13] + Eq2;
        care[1] = care[1] + Eq3;        care[12] = care[12] + Eq4;
        care[2] = care[2] + Eq5;        care[11] = care[11] + Eq6;
        care[3] = care[3] + Eq7;        care[10] = care[10] + Eq8;
        care[4] = care[4] + Eq9;        care[9] = care[9] + Eq10;
        care[5] = care[5] + Eq11;        care[8] = care[8] + Eq12;
        care[6] = care[6] + Eq13;        care[7] = care[7] + Eq14;
    }//fin del metodo Conteo

    public void Resultado(){                                                   //metodo para mostar los resultados del Preseason
        Console.WriteLine("\nResultados:");

        for (int sum = 0; sum <= 6; sum++)                     //BUCLE for
        {
            Console.Write(equipo[sum] + ": " + win[sum] + "W " + care[sum] + "C\t");
            Console.WriteLine(equipo[cont] + ": " + win[cont] + "W " + care[cont] + "C");
            cont = cont + 1;
        }
    }//fin del metodo Resultado


    public void Mostrar(){                                                  //metodo para mostrar tabla de c/a juego PreSeason
        Versus();
        Console.ReadKey();

        Contar();
        Conteo();
        Game();
        
        Resultado();
    }//fin del metodo Mostrar

}//fin de la clase PreSeason
