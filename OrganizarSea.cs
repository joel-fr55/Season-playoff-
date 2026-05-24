//clase para seleccionar y Organizar los equipo para la clase Season
public class OrganizarSea
{
    //                                                             PARA ORDENAR LOS EQUIPOS                                           //
    public String[] equipo = new String[26];                                             //variable para los nombre de los equipo
    public int[] win = new int[26];                                                     //variables para las victorias
    public int[] care = new int[26];                                                    //variables carreras
    public int total = 27;                                                              //variables entrada

    ///********************************************************* PARA LA SEASON ****************************************************///
    public String[] team = new String[22];                                              //variable para los nombre de los team
    public int[] Vic = new int[22];                                                     //variable para los victorias de los team
    public int[] Carr = new int[22];                                                    //variable para los carreras de los team
    public int ent;    //variables entrada
    public int sum = 0;//variable sumatoria


    public void Entrada(){                                      //Metodo para Organizar los Team por Entrada
        Console.WriteLine("\nAhora Ordena los Equipos");

        //Iniciar el bucle for
        for (int cont = 0; cont <= 21; cont++)
        {
            sum = sum + 1;
            do
            {
                Console.Write("Equipo " + sum + ": ");
                int entrada = Convert.ToInt32(Console.ReadLine());
                ent = entrada;
                //equipo[cont] = entrada;

                //colocar el if     //acuerdate tambiem colocar el igual del win y la care
                if (entrada == 1)
                {
                    team[cont] = equipo[0]; equipo[0] = equipo[1]; equipo[1] = equipo[2]; equipo[2] = equipo[3]; equipo[3] = equipo[4]; equipo[4] = equipo[5]; equipo[5] = equipo[6]; equipo[6] = equipo[7]; equipo[7] = equipo[8]; equipo[8] = equipo[9]; equipo[9] = equipo[10]; equipo[10] = equipo[11]; equipo[11] = equipo[12]; equipo[12] = equipo[13]; equipo[13] = equipo[14]; equipo[14] = equipo[15]; equipo[15] = equipo[16]; equipo[16] = equipo[17]; equipo[17] = equipo[18]; equipo[18] = equipo[19]; equipo[19] = equipo[20]; equipo[20] = equipo[21]; equipo[21] = equipo[22]; equipo[22] = equipo[23]; equipo[23] = equipo[24]; equipo[24] = equipo[25];
                    Vic[cont] = win[0]; win[0] = win[1]; win[1] = win[2]; win[2] = win[3]; win[3] = win[4]; win[4] = win[5]; win[5] = win[6]; win[6] = win[7]; win[7] = win[8]; win[8] = win[9]; win[9] = win[10]; win[10] = win[11]; win[11] = win[12]; win[12] = win[13]; win[13] = win[14]; win[14] = win[15]; win[15] = win[16]; win[16] = win[17]; win[17] = win[18]; win[18] = win[19]; win[19] = win[20]; win[20] = win[21]; win[21] = win[22]; win[22] = win[23]; win[23] = win[24]; win[24] = win[25];
                    Carr[cont] = care[0]; care[0] = care[1]; care[1] = care[2]; care[2] = care[3]; care[3] = care[4]; care[4] = care[5]; care[5] = care[6]; care[6] = care[7]; care[7] = care[8]; care[8] = care[9]; care[9] = care[10]; care[10] = care[11]; care[11] = care[12]; care[12] = care[13]; care[13] = care[14]; care[14] = care[15]; care[15] = care[16]; care[16] = care[17]; care[17] = care[18]; care[18] = care[19]; care[19] = care[20]; care[20] = care[21]; care[21] = care[22]; care[22] = care[23]; care[23] = care[24]; care[24] = care[25];
                }

                if (entrada == 2)
                {
                    team[cont] = equipo[1]; equipo[1] = equipo[2]; equipo[2] = equipo[3]; equipo[3] = equipo[4]; equipo[4] = equipo[5]; equipo[5] = equipo[6]; equipo[6] = equipo[7]; equipo[7] = equipo[8]; equipo[8] = equipo[9]; equipo[9] = equipo[10]; equipo[10] = equipo[11]; equipo[11] = equipo[12]; equipo[12] = equipo[13]; equipo[13] = equipo[14]; equipo[14] = equipo[15]; equipo[15] = equipo[16]; equipo[16] = equipo[17]; equipo[17] = equipo[18]; equipo[18] = equipo[19]; equipo[19] = equipo[20]; equipo[20] = equipo[21]; equipo[21] = equipo[22]; equipo[22] = equipo[23]; equipo[23] = equipo[24]; equipo[24] = equipo[25];
                    Vic[cont] = win[1]; win[1] = win[2]; win[2] = win[3]; win[3] = win[4]; win[4] = win[5]; win[5] = win[6]; win[6] = win[7]; win[7] = win[8]; win[8] = win[9]; win[9] = win[10]; win[10] = win[11]; win[11] = win[12]; win[12] = win[13]; win[13] = win[14]; win[14] = win[15]; win[15] = win[16]; win[16] = win[17]; win[17] = win[18]; win[18] = win[19]; win[19] = win[20]; win[20] = win[21]; win[21] = win[22]; win[22] = win[23]; win[23] = win[24]; win[24] = win[25];
                    Carr[cont] = care[1]; care[1] = care[2]; care[2] = care[3]; care[3] = care[4]; care[4] = care[5]; care[5] = care[6]; care[6] = care[7]; care[7] = care[8]; care[8] = care[9]; care[9] = care[10]; care[10] = care[11]; care[11] = care[12]; care[12] = care[13]; care[13] = care[14]; care[14] = care[15]; care[15] = care[16]; care[16] = care[17]; care[17] = care[18]; care[18] = care[19]; care[19] = care[20]; care[20] = care[21]; care[21] = care[22]; care[22] = care[23]; care[23] = care[24]; care[24] = care[25];
                }

                if (entrada == 3)
                {
                    team[cont] = equipo[2]; equipo[2] = equipo[3]; equipo[3] = equipo[4]; equipo[4] = equipo[5]; equipo[5] = equipo[6]; equipo[6] = equipo[7]; equipo[7] = equipo[8]; equipo[8] = equipo[9]; equipo[9] = equipo[10]; equipo[10] = equipo[11]; equipo[11] = equipo[12]; equipo[12] = equipo[13]; equipo[13] = equipo[14]; equipo[14] = equipo[15]; equipo[15] = equipo[16]; equipo[16] = equipo[17]; equipo[17] = equipo[18]; equipo[18] = equipo[19]; equipo[19] = equipo[20]; equipo[20] = equipo[21]; equipo[21] = equipo[22]; equipo[22] = equipo[23]; equipo[23] = equipo[24]; equipo[24] = equipo[25];
                    Vic[cont] = win[2]; win[2] = win[3]; win[3] = win[4]; win[4] = win[5]; win[5] = win[6]; win[6] = win[7]; win[7] = win[8]; win[8] = win[9]; win[9] = win[10]; win[10] = win[11]; win[11] = win[12]; win[12] = win[13]; win[13] = win[14]; win[14] = win[15]; win[15] = win[16]; win[16] = win[17]; win[17] = win[18]; win[18] = win[19]; win[19] = win[20]; win[20] = win[21]; win[21] = win[22]; win[22] = win[23]; win[23] = win[24]; win[24] = win[25];
                    Carr[cont] = care[2]; care[2] = care[3]; care[3] = care[4]; care[4] = care[5]; care[5] = care[6]; care[6] = care[7]; care[7] = care[8]; care[8] = care[9]; care[9] = care[10]; care[10] = care[11]; care[11] = care[12]; care[12] = care[13]; care[13] = care[14]; care[14] = care[15]; care[15] = care[16]; care[16] = care[17]; care[17] = care[18]; care[18] = care[19]; care[19] = care[20]; care[20] = care[21]; care[21] = care[22]; care[22] = care[23]; care[23] = care[24]; care[24] = care[25];
                }

                if (entrada == 4)
                {
                    team[cont] = equipo[3]; equipo[3] = equipo[4]; equipo[4] = equipo[5]; equipo[5] = equipo[6]; equipo[6] = equipo[7]; equipo[7] = equipo[8]; equipo[8] = equipo[9]; equipo[9] = equipo[10]; equipo[10] = equipo[11]; equipo[11] = equipo[12]; equipo[12] = equipo[13]; equipo[13] = equipo[14]; equipo[14] = equipo[15]; equipo[15] = equipo[16]; equipo[16] = equipo[17]; equipo[17] = equipo[18]; equipo[18] = equipo[19]; equipo[19] = equipo[20]; equipo[20] = equipo[21]; equipo[21] = equipo[22]; equipo[22] = equipo[23]; equipo[23] = equipo[24]; equipo[24] = equipo[25];
                    Vic[cont] = win[3]; win[3] = win[4]; win[4] = win[5]; win[5] = win[6]; win[6] = win[7]; win[7] = win[8]; win[8] = win[9]; win[9] = win[10]; win[10] = win[11]; win[11] = win[12]; win[12] = win[13]; win[13] = win[14]; win[14] = win[15]; win[15] = win[16]; win[16] = win[17]; win[17] = win[18]; win[18] = win[19]; win[19] = win[20]; win[20] = win[21]; win[21] = win[22]; win[22] = win[23]; win[23] = win[24]; win[24] = win[25];
                    Carr[cont] = care[3]; care[3] = care[4]; care[4] = care[5]; care[5] = care[6]; care[6] = care[7]; care[7] = care[8]; care[8] = care[9]; care[9] = care[10]; care[10] = care[11]; care[11] = care[12]; care[12] = care[13]; care[13] = care[14]; care[14] = care[15]; care[15] = care[16]; care[16] = care[17]; care[17] = care[18]; care[18] = care[19]; care[19] = care[20]; care[20] = care[21]; care[21] = care[22]; care[22] = care[23]; care[23] = care[24]; care[24] = care[25];
                }

                if (entrada == 5)
                {
                    team[cont] = equipo[4]; equipo[4] = equipo[5]; equipo[5] = equipo[6]; equipo[6] = equipo[7]; equipo[7] = equipo[8]; equipo[8] = equipo[9]; equipo[9] = equipo[10]; equipo[10] = equipo[11]; equipo[11] = equipo[12]; equipo[12] = equipo[13]; equipo[13] = equipo[14]; equipo[14] = equipo[15]; equipo[15] = equipo[16]; equipo[16] = equipo[17]; equipo[17] = equipo[18]; equipo[18] = equipo[19]; equipo[19] = equipo[20]; equipo[20] = equipo[21]; equipo[21] = equipo[22]; equipo[22] = equipo[23]; equipo[23] = equipo[24]; equipo[24] = equipo[25];
                    Vic[cont] = win[4]; win[4] = win[5]; win[5] = win[6]; win[6] = win[7]; win[7] = win[8]; win[8] = win[9]; win[9] = win[10]; win[10] = win[11]; win[11] = win[12]; win[12] = win[13]; win[13] = win[14]; win[14] = win[15]; win[15] = win[16]; win[16] = win[17]; win[17] = win[18]; win[18] = win[19]; win[19] = win[20]; win[20] = win[21]; win[21] = win[22]; win[22] = win[23]; win[23] = win[24]; win[24] = win[25];
                    Carr[cont] = care[4]; care[4] = care[5]; care[5] = care[6]; care[6] = care[7]; care[7] = care[8]; care[8] = care[9]; care[9] = care[10]; care[10] = care[11]; care[11] = care[12]; care[12] = care[13]; care[13] = care[14]; care[14] = care[15]; care[15] = care[16]; care[16] = care[17]; care[17] = care[18]; care[18] = care[19]; care[19] = care[20]; care[20] = care[21]; care[21] = care[22]; care[22] = care[23]; care[23] = care[24]; care[24] = care[25];
                }

                if (entrada == 6)
                {
                    team[cont] = equipo[5]; equipo[5] = equipo[6]; equipo[6] = equipo[7]; equipo[7] = equipo[8]; equipo[8] = equipo[9]; equipo[9] = equipo[10]; equipo[10] = equipo[11]; equipo[11] = equipo[12]; equipo[12] = equipo[13]; equipo[13] = equipo[14]; equipo[14] = equipo[15]; equipo[15] = equipo[16]; equipo[16] = equipo[17]; equipo[17] = equipo[18]; equipo[18] = equipo[19]; equipo[19] = equipo[20]; equipo[20] = equipo[21]; equipo[21] = equipo[22]; equipo[22] = equipo[23]; equipo[23] = equipo[24]; equipo[24] = equipo[25];
                    Vic[cont] = win[5]; win[5] = win[6]; win[6] = win[7]; win[7] = win[8]; win[8] = win[9]; win[9] = win[10]; win[10] = win[11]; win[11] = win[12]; win[12] = win[13]; win[13] = win[14]; win[14] = win[15]; win[15] = win[16]; win[16] = win[17]; win[17] = win[18]; win[18] = win[19]; win[19] = win[20]; win[20] = win[21]; win[21] = win[22]; win[22] = win[23]; win[23] = win[24]; win[24] = win[25];
                    Carr[cont] = care[5]; care[5] = care[6]; care[6] = care[7]; care[7] = care[8]; care[8] = care[9]; care[9] = care[10]; care[10] = care[11]; care[11] = care[12]; care[12] = care[13]; care[13] = care[14]; care[14] = care[15]; care[15] = care[16]; care[16] = care[17]; care[17] = care[18]; care[18] = care[19]; care[19] = care[20]; care[20] = care[21]; care[21] = care[22]; care[22] = care[23]; care[23] = care[24]; care[24] = care[25];
                }

                if (entrada == 7)
                {
                    team[cont] = equipo[6]; equipo[6] = equipo[7]; equipo[7] = equipo[8]; equipo[8] = equipo[9]; equipo[9] = equipo[10]; equipo[10] = equipo[11]; equipo[11] = equipo[12]; equipo[12] = equipo[13]; equipo[13] = equipo[14]; equipo[14] = equipo[15]; equipo[15] = equipo[16]; equipo[16] = equipo[17]; equipo[17] = equipo[18]; equipo[18] = equipo[19]; equipo[19] = equipo[20]; equipo[20] = equipo[21]; equipo[21] = equipo[22]; equipo[22] = equipo[23]; equipo[23] = equipo[24]; equipo[24] = equipo[25];
                    Vic[cont] = win[6]; win[6] = win[7]; win[7] = win[8]; win[8] = win[9]; win[9] = win[10]; win[10] = win[11]; win[11] = win[12]; win[12] = win[13]; win[13] = win[14]; win[14] = win[15]; win[15] = win[16]; win[16] = win[17]; win[17] = win[18]; win[18] = win[19]; win[19] = win[20]; win[20] = win[21]; win[21] = win[22]; win[22] = win[23]; win[23] = win[24]; win[24] = win[25];
                    Carr[cont] = care[6]; care[6] = care[7]; care[7] = care[8]; care[8] = care[9]; care[9] = care[10]; care[10] = care[11]; care[11] = care[12]; care[12] = care[13]; care[13] = care[14]; care[14] = care[15]; care[15] = care[16]; care[16] = care[17]; care[17] = care[18]; care[18] = care[19]; care[19] = care[20]; care[20] = care[21]; care[21] = care[22]; care[22] = care[23]; care[23] = care[24]; care[24] = care[25];
                }

                if (entrada == 8)
                {
                    team[cont] = equipo[7]; equipo[7] = equipo[8]; equipo[8] = equipo[9]; equipo[9] = equipo[10]; equipo[10] = equipo[11]; equipo[11] = equipo[12]; equipo[12] = equipo[13]; equipo[13] = equipo[14]; equipo[14] = equipo[15]; equipo[15] = equipo[16]; equipo[16] = equipo[17]; equipo[17] = equipo[18]; equipo[18] = equipo[19]; equipo[19] = equipo[20]; equipo[20] = equipo[21]; equipo[21] = equipo[22]; equipo[22] = equipo[23]; equipo[23] = equipo[24]; equipo[24] = equipo[25];
                    Vic[cont] = win[7]; win[7] = win[8]; win[8] = win[9]; win[9] = win[10]; win[10] = win[11]; win[11] = win[12]; win[12] = win[13]; win[13] = win[14]; win[14] = win[15]; win[15] = win[16]; win[16] = win[17]; win[17] = win[18]; win[18] = win[19]; win[19] = win[20]; win[20] = win[21]; win[21] = win[22]; win[22] = win[23]; win[23] = win[24]; win[24] = win[25];
                    Carr[cont] = care[7]; care[7] = care[8]; care[8] = care[9]; care[9] = care[10]; care[10] = care[11]; care[11] = care[12]; care[12] = care[13]; care[13] = care[14]; care[14] = care[15]; care[15] = care[16]; care[16] = care[17]; care[17] = care[18]; care[18] = care[19]; care[19] = care[20]; care[20] = care[21]; care[21] = care[22]; care[22] = care[23]; care[23] = care[24]; care[24] = care[25];
                }

                if (entrada == 9)
                {
                    team[cont] = equipo[8]; equipo[8] = equipo[9]; equipo[9] = equipo[10]; equipo[10] = equipo[11]; equipo[11] = equipo[12]; equipo[12] = equipo[13]; equipo[13] = equipo[14]; equipo[14] = equipo[15]; equipo[15] = equipo[16]; equipo[16] = equipo[17]; equipo[17] = equipo[18]; equipo[18] = equipo[19]; equipo[19] = equipo[20]; equipo[20] = equipo[21]; equipo[21] = equipo[22]; equipo[22] = equipo[23]; equipo[23] = equipo[24]; equipo[24] = equipo[25];
                    Vic[cont] = win[8]; win[8] = win[9]; win[9] = win[10]; win[10] = win[11]; win[11] = win[12]; win[12] = win[13]; win[13] = win[14]; win[14] = win[15]; win[15] = win[16]; win[16] = win[17]; win[17] = win[18]; win[18] = win[19]; win[19] = win[20]; win[20] = win[21]; win[21] = win[22]; win[22] = win[23]; win[23] = win[24]; win[24] = win[25];
                    Carr[cont] = care[8]; care[8] = care[9]; care[9] = care[10]; care[10] = care[11]; care[11] = care[12]; care[12] = care[13]; care[13] = care[14]; care[14] = care[15]; care[15] = care[16]; care[16] = care[17]; care[17] = care[18]; care[18] = care[19]; care[19] = care[20]; care[20] = care[21]; care[21] = care[22]; care[22] = care[23]; care[23] = care[24]; care[24] = care[25];
                }

                if (entrada == 10)
                {
                    team[cont] = equipo[9]; equipo[9] = equipo[10]; equipo[10] = equipo[11]; equipo[11] = equipo[12]; equipo[12] = equipo[13]; equipo[13] = equipo[14]; equipo[14] = equipo[15]; equipo[15] = equipo[16]; equipo[16] = equipo[17]; equipo[17] = equipo[18]; equipo[18] = equipo[19]; equipo[19] = equipo[20]; equipo[20] = equipo[21]; equipo[21] = equipo[22]; equipo[22] = equipo[23]; equipo[23] = equipo[24]; equipo[24] = equipo[25];
                    Vic[cont] = win[9]; win[9] = win[10]; win[10] = win[11]; win[11] = win[12]; win[12] = win[13]; win[13] = win[14]; win[14] = win[15]; win[15] = win[16]; win[16] = win[17]; win[17] = win[18]; win[18] = win[19]; win[19] = win[20]; win[20] = win[21]; win[21] = win[22]; win[22] = win[23]; win[23] = win[24]; win[24] = win[25];
                    Carr[cont] = care[9]; care[9] = care[10]; care[10] = care[11]; care[11] = care[12]; care[12] = care[13]; care[13] = care[14]; care[14] = care[15]; care[15] = care[16]; care[16] = care[17]; care[17] = care[18]; care[18] = care[19]; care[19] = care[20]; care[20] = care[21]; care[21] = care[22]; care[22] = care[23]; care[23] = care[24]; care[24] = care[25];
                }


                if (entrada == 11)
                {
                    team[cont] = equipo[10]; equipo[10] = equipo[11]; equipo[11] = equipo[12]; equipo[12] = equipo[13]; equipo[13] = equipo[14]; equipo[14] = equipo[15]; equipo[15] = equipo[16]; equipo[16] = equipo[17]; equipo[17] = equipo[18]; equipo[18] = equipo[19]; equipo[19] = equipo[20]; equipo[20] = equipo[21]; equipo[21] = equipo[22]; equipo[22] = equipo[23]; equipo[23] = equipo[24]; equipo[24] = equipo[25];
                    Vic[cont] = win[10]; win[10] = win[11]; win[11] = win[12]; win[12] = win[13]; win[13] = win[14]; win[14] = win[15]; win[15] = win[16]; win[16] = win[17]; win[17] = win[18]; win[18] = win[19]; win[19] = win[20]; win[20] = win[21]; win[21] = win[22]; win[22] = win[23]; win[23] = win[24]; win[24] = win[25];
                    Carr[cont] = care[10]; care[10] = care[11]; care[11] = care[12]; care[12] = care[13]; care[13] = care[14]; care[14] = care[15]; care[15] = care[16]; care[16] = care[17]; care[17] = care[18]; care[18] = care[19]; care[19] = care[20]; care[20] = care[21]; care[21] = care[22]; care[22] = care[23]; care[23] = care[24]; care[24] = care[25];
                }

                if (entrada == 12)
                {
                    team[cont] = equipo[11]; equipo[11] = equipo[12]; equipo[12] = equipo[13]; equipo[13] = equipo[14]; equipo[14] = equipo[15]; equipo[15] = equipo[16]; equipo[16] = equipo[17]; equipo[17] = equipo[18]; equipo[18] = equipo[19]; equipo[19] = equipo[20]; equipo[20] = equipo[21]; equipo[21] = equipo[22]; equipo[22] = equipo[23]; equipo[23] = equipo[24]; equipo[24] = equipo[25];
                    Vic[cont] = win[11]; win[11] = win[12]; win[12] = win[13]; win[13] = win[14]; win[14] = win[15]; win[15] = win[16]; win[16] = win[17]; win[17] = win[18]; win[18] = win[19]; win[19] = win[20]; win[20] = win[21]; win[21] = win[22]; win[22] = win[23]; win[23] = win[24]; win[24] = win[25];
                    Carr[cont] = care[11]; care[11] = care[12]; care[12] = care[13]; care[13] = care[14]; care[14] = care[15]; care[15] = care[16]; care[16] = care[17]; care[17] = care[18]; care[18] = care[19]; care[19] = care[20]; care[20] = care[21]; care[21] = care[22]; care[22] = care[23]; care[23] = care[24]; care[24] = care[25];
                }

                if (entrada == 13)
                {
                    team[cont] = equipo[12]; equipo[12] = equipo[13]; equipo[13] = equipo[14]; equipo[14] = equipo[15]; equipo[15] = equipo[16]; equipo[16] = equipo[17]; equipo[17] = equipo[18]; equipo[18] = equipo[19]; equipo[19] = equipo[20]; equipo[20] = equipo[21]; equipo[21] = equipo[22]; equipo[22] = equipo[23]; equipo[23] = equipo[24]; equipo[24] = equipo[25];
                    Vic[cont] = win[12]; win[12] = win[13]; win[13] = win[14]; win[14] = win[15]; win[15] = win[16]; win[16] = win[17]; win[17] = win[18]; win[18] = win[19]; win[19] = win[20]; win[20] = win[21]; win[21] = win[22]; win[22] = win[23]; win[23] = win[24]; win[24] = win[25];
                    Carr[cont] = care[12]; care[12] = care[13]; care[13] = care[14]; care[14] = care[15]; care[15] = care[16]; care[16] = care[17]; care[17] = care[18]; care[18] = care[19]; care[19] = care[20]; care[20] = care[21]; care[21] = care[22]; care[22] = care[23]; care[23] = care[24]; care[24] = care[25];
                }

                if (entrada == 14)
                {
                    team[cont] = equipo[13]; equipo[13] = equipo[14]; equipo[14] = equipo[15]; equipo[15] = equipo[16]; equipo[16] = equipo[17]; equipo[17] = equipo[18]; equipo[18] = equipo[19]; equipo[19] = equipo[20]; equipo[20] = equipo[21]; equipo[21] = equipo[22]; equipo[22] = equipo[23]; equipo[23] = equipo[24]; equipo[24] = equipo[25];
                    Vic[cont] = win[13]; win[13] = win[14]; win[14] = win[15]; win[15] = win[16]; win[16] = win[17]; win[17] = win[18]; win[18] = win[19]; win[19] = win[20]; win[20] = win[21]; win[21] = win[22]; win[22] = win[23]; win[23] = win[24]; win[24] = win[25];
                    Carr[cont] = care[13]; care[13] = care[14]; care[14] = care[15]; care[15] = care[16]; care[16] = care[17]; care[17] = care[18]; care[18] = care[19]; care[19] = care[20]; care[20] = care[21]; care[21] = care[22]; care[22] = care[23]; care[23] = care[24]; care[24] = care[25];
                }

                if (entrada == 15)
                {
                    team[cont] = equipo[14]; equipo[14] = equipo[15]; equipo[15] = equipo[16]; equipo[16] = equipo[17]; equipo[17] = equipo[18]; equipo[18] = equipo[19]; equipo[19] = equipo[20]; equipo[20] = equipo[21]; equipo[21] = equipo[22]; equipo[22] = equipo[23]; equipo[23] = equipo[24]; equipo[24] = equipo[25];
                    Vic[cont] = win[14]; win[14] = win[15]; win[15] = win[16]; win[16] = win[17]; win[17] = win[18]; win[18] = win[19]; win[19] = win[20]; win[20] = win[21]; win[21] = win[22]; win[22] = win[23]; win[23] = win[24]; win[24] = win[25];
                    Carr[cont] = care[14]; care[14] = care[15]; care[15] = care[16]; care[16] = care[17]; care[17] = care[18]; care[18] = care[19]; care[19] = care[20]; care[20] = care[21]; care[21] = care[22]; care[22] = care[23]; care[23] = care[24]; care[24] = care[25];
                }

                if (entrada == 16)
                {
                    team[cont] = equipo[15]; equipo[15] = equipo[16]; equipo[16] = equipo[17]; equipo[17] = equipo[18]; equipo[18] = equipo[19]; equipo[19] = equipo[20]; equipo[20] = equipo[21]; equipo[21] = equipo[22]; equipo[22] = equipo[23]; equipo[23] = equipo[24]; equipo[24] = equipo[25];
                    Vic[cont] = win[15]; win[15] = win[16]; win[16] = win[17]; win[17] = win[18]; win[18] = win[19]; win[19] = win[20]; win[20] = win[21]; win[21] = win[22]; win[22] = win[23]; win[23] = win[24]; win[24] = win[25];
                    Carr[cont] = care[15]; care[15] = care[16]; care[16] = care[17]; care[17] = care[18]; care[18] = care[19]; care[19] = care[20]; care[20] = care[21]; care[21] = care[22]; care[22] = care[23]; care[23] = care[24]; care[24] = care[25];
                }

                if (entrada == 17)
                {
                    team[cont] = equipo[16]; equipo[16] = equipo[17]; equipo[17] = equipo[18]; equipo[18] = equipo[19]; equipo[19] = equipo[20]; equipo[20] = equipo[21]; equipo[21] = equipo[22]; equipo[22] = equipo[23]; equipo[23] = equipo[24]; equipo[24] = equipo[25];
                    Vic[cont] = win[16]; win[16] = win[17]; win[17] = win[18]; win[18] = win[19]; win[19] = win[20]; win[20] = win[21]; win[21] = win[22]; win[22] = win[23]; win[23] = win[24]; win[24] = win[25];
                    Carr[cont] = care[16]; care[16] = care[17]; care[17] = care[18]; care[18] = care[19]; care[19] = care[20]; care[20] = care[21]; care[21] = care[22]; care[22] = care[23]; care[23] = care[24]; care[24] = care[25];
                }

                if (entrada == 18)
                {
                    team[cont] = equipo[17]; equipo[17] = equipo[18]; equipo[18] = equipo[19]; equipo[19] = equipo[20]; equipo[20] = equipo[21]; equipo[21] = equipo[22]; equipo[22] = equipo[23]; equipo[23] = equipo[24]; equipo[24] = equipo[25];
                    Vic[cont] = win[17]; win[17] = win[18]; win[18] = win[19]; win[19] = win[20]; win[20] = win[21]; win[21] = win[22]; win[22] = win[23]; win[23] = win[24]; win[24] = win[25];
                    Carr[cont] = care[17]; care[17] = care[18]; care[18] = care[19]; care[19] = care[20]; care[20] = care[21]; care[21] = care[22]; care[22] = care[23]; care[23] = care[24]; care[24] = care[25];
                }

                if (entrada == 19)
                {
                    team[cont] = equipo[18]; equipo[18] = equipo[19]; equipo[19] = equipo[20]; equipo[20] = equipo[21]; equipo[21] = equipo[22]; equipo[22] = equipo[23]; equipo[23] = equipo[24]; equipo[24] = equipo[25];
                    Vic[cont] = win[18]; win[18] = win[19]; win[19] = win[20]; win[20] = win[21]; win[21] = win[22]; win[22] = win[23]; win[23] = win[24]; win[24] = win[25];
                    Carr[cont] = care[18]; care[18] = care[19]; care[19] = care[20]; care[20] = care[21]; care[21] = care[22]; care[22] = care[23]; care[23] = care[24]; care[24] = care[25];
                }

                if (entrada == 20)
                {
                    team[cont] = equipo[19]; equipo[19] = equipo[20]; equipo[20] = equipo[21]; equipo[21] = equipo[22]; equipo[22] = equipo[23]; equipo[23] = equipo[24]; equipo[24] = equipo[25];
                    Vic[cont] = win[19]; win[19] = win[20]; win[20] = win[21]; win[21] = win[22]; win[22] = win[23]; win[23] = win[24]; win[24] = win[25];
                    Carr[cont] = care[19]; care[19] = care[20]; care[20] = care[21]; care[21] = care[22]; care[22] = care[23]; care[23] = care[24]; care[24] = care[25];
                }

                if (entrada == 21)
                {
                    team[cont] = equipo[20]; equipo[20] = equipo[21]; equipo[21] = equipo[22]; equipo[22] = equipo[23]; equipo[23] = equipo[24]; equipo[24] = equipo[25];
                    Vic[cont] = win[20]; win[20] = win[21]; win[21] = win[22]; win[22] = win[23]; win[23] = win[24]; win[24] = win[25];
                    Carr[cont] = care[20]; care[20] = care[21]; care[21] = care[22]; care[22] = care[23]; care[23] = care[24]; care[24] = care[25];
                }

                if (entrada == 22) { team[cont] = equipo[21]; equipo[21] = equipo[22]; equipo[22] = equipo[23]; equipo[23] = equipo[24]; equipo[24] = equipo[25]; Vic[cont] = win[21]; win[21] = win[22]; win[22] = win[23]; win[23] = win[24]; win[24] = win[25]; Carr[cont] = care[21]; care[21] = care[22]; care[22] = care[23]; care[23] = care[24]; care[24] = care[25]; }
                if (entrada == 23) { team[cont] = equipo[22]; equipo[22] = equipo[23]; equipo[23] = equipo[24]; equipo[24] = equipo[25]; Vic[cont] = win[22]; win[22] = win[23]; win[23] = win[24]; win[24] = win[25]; Carr[cont] = care[22]; care[22] = care[23]; care[23] = care[24]; care[24] = care[25]; }
                if (entrada == 24) { team[cont] = equipo[23]; equipo[23] = equipo[24]; equipo[24] = equipo[25]; Vic[cont] = win[23]; win[23] = win[24]; win[24] = win[25]; Carr[cont] = care[23]; care[23] = care[24]; care[24] = care[25]; }
                if (entrada == 25) { team[cont] = equipo[24]; equipo[24] = equipo[25]; Vic[cont] = win[24]; win[24] = win[25]; Carr[cont] = care[24]; care[24] = care[25]; }
                if (entrada == 26) { team[cont] = equipo[25]; Vic[cont] = win[25]; Carr[cont] = care[25]; }

            } while (ent >= total);
            total = total - 2;
            equipo[total] = " ";
            win[total] = 0;
            care[total] = 0;
            total = total + 1;
            //es sumatoria
            if (cont < 4) { Console.Write("\n"); Tabla(); }//BIEN
            if (cont >= 4 && cont < 7) { Console.Write("\n"); Tabla2(); }//BIEN
            if (cont >= 7 && cont < 11) { Console.Write("\n"); Tabla3(); }//BIEN
            if (cont >= 11 && cont < 16) { Console.Write("\n"); Tabla4(); }//BIEN
            if (cont >= 16 && cont < 21) { Console.Write("\n"); Tabla5(); }//BIEN
        }
    }//fin del metodo Entrada

    public void Tabla(){                                      //Metodo para mostrar los 24 equipos seleccionable
        Console.Write(" 1) " + equipo[0] + ":" + win[0] + "W-" + care[0] + "C\t" + " 2) " + equipo[1] + ":" + win[1] + "W-" + care[1] + "C\t");
        Console.Write(" 3) " + equipo[2] + ":" + win[2] + "W-" + care[2] + "C\t" + " 4) " + equipo[3] + ":" + win[3] + "W-" + care[3] + "C\t");
        Console.Write(" 5) " + equipo[4] + ":" + win[4] + "W-" + care[4] + "C\t" + " 6) " + equipo[5] + ":" + win[5] + "W-" + care[5] + "C\t");
        Console.WriteLine(" 7) " + equipo[6] + ":" + win[6] + "W-" + care[6] + "C\t");

        Console.Write(" 8) " + equipo[7] + ":" + win[7] + "W-" + care[7] + "C\t" + " 9) " + equipo[8] + ":" + win[8] + "W-" + care[8] + "C\t");
        Console.Write("10) " + equipo[9] + ":" + win[9] + "W-" + care[9] + "C\t" + "11) " + equipo[10] + ":" + win[10] + "W-" + care[10] + "C\t");
        Console.Write("12) " + equipo[11] + ":" + win[11] + "W-" + care[11] + "C\t" + "13) " + equipo[12] + ":" + win[12] + "W-" + care[12] + "C\t");
        Console.WriteLine("14) " + equipo[13] + ":" + win[13] + "W-" + care[13] + "C\t");

        Console.Write("15) " + equipo[14] + ":" + win[14] + "W-" + care[14] + "C\t" + "16) " + equipo[15] + ":" + win[15] + "W-" + care[15] + "C\t");
        Console.Write("17) " + equipo[16] + ":" + win[16] + "W-" + care[16] + "C\t" + "18) " + equipo[17] + ":" + win[17] + "W-" + care[17] + "C\t");
        Console.Write("19) " + equipo[18] + ":" + win[18] + "W-" + care[18] + "C\t" + "20) " + equipo[19] + ":" + win[19] + "W-" + care[19] + "C\t");
        Console.WriteLine("21) " + equipo[20] + ":" + win[20] + "W-" + care[20] + "C\t");

        Console.Write("22) " + equipo[21] + ":" + win[21] + "W-" + care[21] + "C\t" + "23) " + equipo[22] + ":" + win[22] + "W-" + care[22] + "C\t");
        Console.Write("24) " + equipo[23] + ":" + win[23] + "W-" + care[23] + "C\t" + "25) " + equipo[24] + ":" + win[24] + "W-" + care[24] + "C\t");
        Console.WriteLine("26) " + equipo[25] + ":" + win[25] + "W-" + care[25] + "C\t");
    }//fin del metodo Tabla

    public void Tabla2(){                                      //Metodo para mostrar los 21 equipos seleccionable
        Console.Write(" 1) " + equipo[0] + ":" + win[0] + "W-" + care[0] + "C\t" + " 2) " + equipo[1] + ":" + win[1] + "W-" + care[1] + "C\t");
        Console.Write(" 3) " + equipo[2] + ":" + win[2] + "W-" + care[2] + "C\t" + " 4) " + equipo[3] + ":" + win[3] + "W-" + care[3] + "C\t");
        Console.WriteLine(" 5) " + equipo[4] + ":" + win[4] + "W-" + care[4] + "C\t" + " 6) " + equipo[5] + ":" + win[5] + "W-" + care[5] + "C\t");

        Console.Write(" 7) " + equipo[6] + ":" + win[6] + "W-" + care[6] + "C\t" + " 8) " + equipo[7] + ":" + win[7] + "W-" + care[7] + "C\t");
        Console.Write(" 9) " + equipo[8] + ":" + win[8] + "W-" + care[8] + "C\t" + "10) " + equipo[9] + ":" + win[9] + "W-" + care[9] + "C\t");
        Console.WriteLine("11) " + equipo[10] + ":" + win[10] + "W-" + care[10] + "C\t" + "12) " + equipo[11] + ":" + win[11] + "W-" + care[11] + "C\t");

        Console.Write("13) " + equipo[12] + ":" + win[12] + "W-" + care[12] + "C\t" + "14) " + equipo[13] + ":" + win[13] + "W-" + care[13] + "C\t");
        Console.Write("15) " + equipo[14] + ":" + win[14] + "W-" + care[14] + "C\t" + "16) " + equipo[15] + ":" + win[15] + "W-" + care[15] + "C\t");
        Console.WriteLine("17) " + equipo[16] + ":" + win[16] + "W-" + care[16] + "C\t" + "18) " + equipo[17] + ":" + win[17] + "W-" + care[17] + "C\t");

        Console.Write("19) " + equipo[18] + ":" + win[18] + "W-" + care[18] + "C\t" + "20) " + equipo[19] + ":" + win[19] + "W-" + care[19] + "C\t");
        Console.WriteLine("21) " + equipo[20] + ":" + win[20] + "W-" + care[20] + "C\t");
    }//fin del metodo Tabla2
    
    public void Tabla3(){                                      //Metodo para mostrar los 21 equipos seleccionable
        Console.Write(" 1) " + equipo[0] + ":" + win[0] + "W-" + care[0] + "C\t" + " 2) " + equipo[1] + ":" + win[1] + "W-" + care[1] + "C\t");
        Console.Write(" 3) " + equipo[2] + ":" + win[2] + "W-" + care[2] + "C\t" + " 4) " + equipo[3] + ":" + win[3] + "W-" + care[3] + "C\t");
        Console.WriteLine(" 5) " + equipo[4] + ":" + win[4] + "W-" + care[4] + "C");

        Console.Write(" 6) " + equipo[5] + ":" + win[5] + "W-" + care[5] + "C\t" + " 7) " + equipo[6] + ":" + win[6] + "W-" + care[6] + "C\t");
        Console.Write(" 8) " + equipo[7] + ":" + win[7] + "W-" + care[7] + "C\t" + " 9) " + equipo[8] + ":" + win[8] + "W-" + care[8] + "C\t");
        Console.WriteLine("10) " + equipo[9] + ":" + win[9] + "W-" + care[9] + "C");

        Console.Write("11) " + equipo[10] + ":" + win[10] + "W-" + care[10] + "C\t" + "12) " + equipo[11] + ":" + win[11] + "W-" + care[11] + "C\t");
        Console.WriteLine("13) " + equipo[12] + ":" + win[12] + "W-" + care[12] + "C\t" + "14) " + equipo[13] + ":" + win[13] + "W-" + care[13] + "C\t");

        Console.Write("15) " + equipo[14] + ":" + win[14] + "W-" + care[14] + "C\t" + "16) " + equipo[15] + ":" + win[15] + "W-" + care[15] + "C\t");
        Console.WriteLine("17) " + equipo[16] + ":" + win[16] + "W-" + care[16] + "C\t" + "18) " + equipo[17] + ":" + win[17] + "W-" + care[17] + "C\t");
    }//fin del metodo Tabla3
    
    public void Tabla4(){                                      //Metodo para mostrar los 21 equipos seleccionable
        Console.Write(" 1) " + equipo[0] + ":" + win[0] + "W-" + care[0] + "C\t" + " 2) " + equipo[1] + ":" + win[1] + "W-" + care[1] + "C\t");
        Console.WriteLine(" 3) " + equipo[2] + ":" + win[2] + "W-" + care[2] + "C\t" + " 4) " + equipo[3] + ":" + win[3] + "W-" + care[3] + "C\t");

        Console.Write(" 5) " + equipo[4] + ":" + win[4] + "W-" + care[4] + "C\t" + " 6) " + equipo[5] + ":" + win[5] + "W-" + care[5] + "C\t");
        Console.WriteLine(" 7) " + equipo[6] + ":" + win[6] + "W-" + care[6] + "C\t" + " 8) " + equipo[7] + ":" + win[7] + "W-" + care[7] + "C\t");

        Console.Write(" 9) " + equipo[8] + ":" + win[8] + "W-" + care[8] + "C\t" + "10) " + equipo[9] + ":" + win[9] + "W-" + care[9] + "C\t");
        Console.WriteLine("11) " + equipo[10] + ":" + win[10] + "W-" + care[10] + "C");

        Console.Write("12) " + equipo[11] + ":" + win[11] + "W-" + care[11] + "C\t" + "13) " + equipo[12] + ":" + win[12] + "W-" + care[12] + "C\t");
        Console.WriteLine("14) " + equipo[13] + ":" + win[13] + "W-" + care[13] + "C");
    }//fin del metodo Tabla4

    public void Tabla5(){                                     //Metodo para mostrar los 8 equipos seleccionable 
        Console.Write(" 1) " + equipo[0] + ":" + win[0] + "W-" + care[0] + "C\t" + " 2) " + equipo[1] + ":" + win[1] + "W-" + care[1] + "C\t");
        Console.WriteLine(" 3) " + equipo[2] + ":" + win[2] + "W-" + care[2] + "C\t");

        Console.Write(" 4) " + equipo[3] + ":" + win[3] + "W-" + care[3] + "C\t" + " 5) " + equipo[4] + ":" + win[4] + "W-" + care[4] + "C\t");
        Console.WriteLine(" 6) " + equipo[5] + ":" + win[5] + "W-" + care[5] + "C\t");

        Console.Write(" 7) " + equipo[6] + ":" + win[6] + "W-" + care[6] + "C\t" + " 8) " + equipo[7] + ":" + win[7] + "W-" + care[7] + "C\t");
        Console.WriteLine(" 9) " + equipo[8] + ":" + win[8] + "W-" + care[8] + "C\t");
    }//fin del metodo Tabla5

    public void MostrarPosisiones(){                                      //Metodo para mostrar las variables en Orden
        Console.WriteLine("\nPOSICIONES:");
        sum = 11;
        for (int cont = 0; cont <= 10; cont++)
        {
            Console.Write(team[cont] + ":" + Vic[cont] + "W-" + Carr[cont] + "C\t\t");
            Console.WriteLine(team[sum] + ":" + Vic[sum] + "W-" + Carr[sum] + "C");
            sum++;
        }

    }//fin del metodo Mostrar    

    public void Mostrar(){                                      //Metodo para mostrar los metodos
        Console.WriteLine("\nSelecciones los 22 equipos:");
        Tabla();
        Entrada();
        //MostrarPosisiones();
    }//FIN de la clase Mostrar

}//fin de la clase OrganizarSea
