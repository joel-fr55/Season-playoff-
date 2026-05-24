//clase inicial
Console.WriteLine("Bienvenido");

Liga2 laLiga2 = new Liga2();
laLiga2.MostrarResultado();

Liga3 laLiga3 = new Liga3();
laLiga3.MostrarResultado();

//Organizar los Equipos
Organizar PreOrg = new Organizar();
PreOrg.Entrada();

for (int cont = 0; cont <= 13; cont++)                                      //BUCLE FOR
{
    if (PreOrg.equipo[cont] == "I") { PreOrg.win[cont] = laLiga2.I; PreOrg.care[cont] = laLiga2.CaI; }
    if (PreOrg.equipo[cont] == "J") { PreOrg.win[cont] = laLiga2.J; PreOrg.care[cont] = laLiga2.CaJ; }
    if (PreOrg.equipo[cont] == "K") { PreOrg.win[cont] = laLiga2.K; PreOrg.care[cont] = laLiga2.CaK; }
    if (PreOrg.equipo[cont] == "N") { PreOrg.win[cont] = laLiga2.N; PreOrg.care[cont] = laLiga2.CaN; }
    if (PreOrg.equipo[cont] == "O") { PreOrg.win[cont] = laLiga2.O; PreOrg.care[cont] = laLiga2.CaO; }
    if (PreOrg.equipo[cont] == "Q") { PreOrg.win[cont] = laLiga2.Q; PreOrg.care[cont] = laLiga2.CaQ; }
    if (PreOrg.equipo[cont] == "W") { PreOrg.win[cont] = laLiga2.W; PreOrg.care[cont] = laLiga2.CaW; }
    if (PreOrg.equipo[cont] == "X") { PreOrg.win[cont] = laLiga2.X; PreOrg.care[cont] = laLiga2.CaX; }
    if (PreOrg.equipo[cont] == "Z") { PreOrg.win[cont] = laLiga2.Z; PreOrg.care[cont] = laLiga2.CaZ; }
    if (PreOrg.equipo[cont] == "R") { PreOrg.win[cont] = laLiga3.R; PreOrg.care[cont] = laLiga3.CaR; }
    if (PreOrg.equipo[cont] == "S") { PreOrg.win[cont] = laLiga3.S; PreOrg.care[cont] = laLiga3.CaS; }
    if (PreOrg.equipo[cont] == "T") { PreOrg.win[cont] = laLiga3.T; PreOrg.care[cont] = laLiga3.CaT; }
    if (PreOrg.equipo[cont] == "U") { PreOrg.win[cont] = laLiga3.U; PreOrg.care[cont] = laLiga3.CaU; }
    if (PreOrg.equipo[cont] == "V") { PreOrg.win[cont] = laLiga3.V; PreOrg.care[cont] = laLiga3.CaV; }
}

//AQUI MUESTRA LOS RESULTADOS DE LA ENTRADA Y ORGANIZACION DE DATOS
PreOrg.Mostrar();
Console.ReadKey();

////////////////////////////////////////////////////////////////////////////////////
PreSeason Pre = new PreSeason();
//asignar los equipos a la  clase PreSeason 
for (int cont = 0; cont <= 13; cont++)
{ Pre.equipo[cont] = PreOrg.equipo[cont]; }

//asignar victorias a la  clase PreSeason
for (int cont = 0; cont <= 13; cont++)
{ Pre.win[cont] = PreOrg.win[cont]; }

//asignar carreras a la  clase PreSeason
for (int cont = 0; cont <= 13; cont++)
{ Pre.care[cont] = PreOrg.care[cont]; }

Pre.Mostrar();
Console.ReadKey();

//Instanciar la liga 1
Liga1 laLiga1 = new Liga1();
laLiga1.ResultadosVC();
Console.ReadKey();
////////////////////////////////////////////////////////////////////////////////////

//organizar la temporada
OrganizarSea SeaOrg = new OrganizarSea();

//asignar las liga 2 y 3
for (int cont = 0; cont <= 13; cont++)
{ SeaOrg.equipo[cont] = Pre.equipo[cont]; }
//asignar la liga 1 
SeaOrg.equipo[14]="A"; SeaOrg.equipo[15]="B"; SeaOrg.equipo[16]="C"; SeaOrg.equipo[17]="D"; SeaOrg.equipo[18]="E";SeaOrg.equipo[19] = "F"; 
SeaOrg.equipo[20]="G"; SeaOrg.equipo[21]="H"; SeaOrg.equipo[22]="M"; SeaOrg.equipo[23]="P"; SeaOrg.equipo[24]="L"; SeaOrg.equipo[25]="Y";

//asignar victorias a la  clase Season
for (int cont = 0; cont <= 13; cont++)
{ SeaOrg.win[cont] = Pre.win[cont]; }
SeaOrg.win[14]=laLiga1.A; SeaOrg.win[15]=laLiga1.B; SeaOrg.win[16]=laLiga1.C; SeaOrg.win[17]=laLiga1.D; SeaOrg.win[18]=laLiga1.E; SeaOrg.win[19]=laLiga1.F;
SeaOrg.win[20]=laLiga1.G; SeaOrg.win[21]=laLiga1.H; SeaOrg.win[22]=laLiga1.M; SeaOrg.win[23]=laLiga1.P; SeaOrg.win[24]=laLiga1.L; SeaOrg.win[25] = laLiga1.Y;

//asignar carreras a la  clase Season
for (int cont = 0; cont <= 13; cont++)
{ SeaOrg.care[cont] = Pre.care[cont]; }
SeaOrg.care[14]=laLiga1.CA; SeaOrg.care[15]=laLiga1.CB; SeaOrg.care[16]=laLiga1.CC; SeaOrg.care[17]=laLiga1.CD; SeaOrg.care[18]=laLiga1.CE; SeaOrg.care[19]=laLiga1.CF;
SeaOrg.care[20]=laLiga1.CG; SeaOrg.care[21]=laLiga1.CH; SeaOrg.care[22]=laLiga1.CM; SeaOrg.care[23]=laLiga1.CP; SeaOrg.care[24]=laLiga1.CL; SeaOrg.care[25]=laLiga1.CY;

SeaOrg.Mostrar();
Console.ReadKey();
////////////////////////////////////////////////////////////////////////////////////
Season TheSeason = new Season();
//PARAR EL CODIGO AQUI
for (int cont = 0; cont <= 21; cont++)
{ TheSeason.team[cont] = SeaOrg.team[cont]; }

//TheSeason.a();
TheSeason.Mostrar();
Console.ReadKey();
/////////////////////////////////////////////////////////////////////////////////////
Division theDivision = new Division();
theDivision.WinD[0] = laLiga1.A; theDivision.WinD[1] = laLiga1.B; theDivision.WinD[2] = laLiga1.C; theDivision.WinD[3] = laLiga1.D;
theDivision.CarD[0] = laLiga1.CA; theDivision.CarD[1] = laLiga1.CB; theDivision.CarD[2] = laLiga1.CC; theDivision.CarD[3] = laLiga1.CD;

theDivision.WinD[4] = laLiga1.E; theDivision.WinD[5] = laLiga1.F; theDivision.WinD[6] = laLiga1.G; theDivision.WinD[7] = laLiga1.H;
theDivision.CarD[4] = laLiga1.CE; theDivision.CarD[5] = laLiga1.CF; theDivision.CarD[6] = laLiga1.CG; theDivision.CarD[7] = laLiga1.CH;

theDivision.WinD[8] = laLiga2.I; theDivision.WinD[9] = laLiga2.J; theDivision.WinD[10] = laLiga2.K; theDivision.WinD[11] = laLiga1.L;
theDivision.CarD[8] = laLiga2.CaI; theDivision.CarD[9] = laLiga2.CaJ; theDivision.CarD[10] = laLiga2.CaK; theDivision.CarD[11] = laLiga1.CL;

theDivision.WinD[12] = laLiga1.M; theDivision.WinD[13] = laLiga2.N; theDivision.WinD[14] = laLiga2.O; theDivision.WinD[15] = laLiga1.P; theDivision.WinD[16] = laLiga2.Q;
theDivision.CarD[12] = laLiga1.CM; theDivision.CarD[13] = laLiga2.CaN; theDivision.CarD[14] = laLiga2.CaO; theDivision.CarD[15] = laLiga1.CP; theDivision.CarD[16] = laLiga2.CaQ;

theDivision.WinD[17] = laLiga3.R; theDivision.WinD[18] = laLiga3.S; theDivision.WinD[19] = laLiga3.T; theDivision.WinD[20] = laLiga3.U; theDivision.WinD[21] = laLiga3.V;
theDivision.CarD[17] = laLiga3.CaR; theDivision.CarD[18] = laLiga3.CaS; theDivision.CarD[19] = laLiga3.CaT; theDivision.CarD[20] = laLiga3.CaU; theDivision.CarD[21] = laLiga3.CaV;

theDivision.WinD[22] = laLiga2.W; theDivision.WinD[23] = laLiga2.X; theDivision.WinD[24] = laLiga1.Y; theDivision.WinD[25] = laLiga2.Z;
theDivision.CarD[22] = laLiga2.CaW; theDivision.CarD[23] = laLiga2.CaX; theDivision.CarD[24] = laLiga1.CY; theDivision.CarD[25] = laLiga2.CaZ;

for (int cont = 0; cont <= 21; cont++){                                      //BUCLE FOR{
if (TheSeason.team[cont] == "A") { theDivision.WinD[0] = TheSeason.VicS[cont] + laLiga1.A; theDivision.CarD[0] = TheSeason.CarS[cont] + laLiga1.CA; }
if (TheSeason.team[cont] == "B") { theDivision.WinD[1] = TheSeason.VicS[cont] + laLiga1.B; theDivision.CarD[1] = TheSeason.CarS[cont] + laLiga1.CB; }
if (TheSeason.team[cont] == "C") { theDivision.WinD[2] = TheSeason.VicS[cont] + laLiga1.C; theDivision.CarD[2] = TheSeason.CarS[cont] + laLiga1.CC; }
if (TheSeason.team[cont] == "D") { theDivision.WinD[3] = TheSeason.VicS[cont] + laLiga1.D; theDivision.CarD[3] = TheSeason.CarS[cont] + laLiga1.CD; }

if (TheSeason.team[cont] == "E") { theDivision.WinD[4] = TheSeason.VicS[cont] + laLiga1.E; theDivision.CarD[4] = TheSeason.CarS[cont] + laLiga1.CE; }
if (TheSeason.team[cont] == "F") { theDivision.WinD[5] = TheSeason.VicS[cont] + laLiga1.F; theDivision.CarD[5] = TheSeason.CarS[cont] + laLiga1.CF; }
if (TheSeason.team[cont] == "G") { theDivision.WinD[6] = TheSeason.VicS[cont] + laLiga1.G; theDivision.CarD[6] = TheSeason.CarS[cont] + laLiga1.CG; }
if (TheSeason.team[cont] == "H") { theDivision.WinD[7] = TheSeason.VicS[cont] + laLiga1.H; theDivision.CarD[7] = TheSeason.CarS[cont] + laLiga1.CH; }

if (TheSeason.team[cont] == "I") { theDivision.WinD[8] = TheSeason.VicS[cont] + laLiga2.I; theDivision.CarD[8] = TheSeason.CarS[cont] + laLiga2.CaI; }
if (TheSeason.team[cont] == "J") { theDivision.WinD[9] = TheSeason.VicS[cont] + laLiga2.J; theDivision.CarD[9] = TheSeason.CarS[cont] + laLiga2.CaJ; }
if (TheSeason.team[cont] == "K") { theDivision.WinD[10] = TheSeason.VicS[cont] + laLiga2.K; theDivision.CarD[10] = TheSeason.CarS[cont] + laLiga2.CaK; }
if (TheSeason.team[cont] == "L") { theDivision.WinD[11] = TheSeason.VicS[cont] + laLiga1.L; theDivision.CarD[11] = TheSeason.CarS[cont] + laLiga1.CL; }

if (TheSeason.team[cont] == "M") { theDivision.WinD[12] = TheSeason.VicS[cont] + laLiga1.M; theDivision.CarD[12] = TheSeason.CarS[cont] + laLiga1.CM; }
if (TheSeason.team[cont] == "N") { theDivision.WinD[13] = TheSeason.VicS[cont] + laLiga2.N; theDivision.CarD[13] = TheSeason.CarS[cont] + laLiga2.CaN; }
if (TheSeason.team[cont] == "O") { theDivision.WinD[14] = TheSeason.VicS[cont] + laLiga2.O; theDivision.CarD[14] = TheSeason.CarS[cont] + laLiga2.CaO; }
if (TheSeason.team[cont] == "P") { theDivision.WinD[15] = TheSeason.VicS[cont] + laLiga1.P; theDivision.CarD[15] = TheSeason.CarS[cont] + laLiga1.CP; }
if (TheSeason.team[cont] == "Q") { theDivision.WinD[16] = TheSeason.VicS[cont] + laLiga2.Q; theDivision.CarD[16] = TheSeason.CarS[cont] + laLiga2.CaQ; }

if (TheSeason.team[cont] == "R") { theDivision.WinD[17] = TheSeason.VicS[cont] + laLiga3.R; theDivision.CarD[17] = TheSeason.CarS[cont] + laLiga3.CaR; }
if (TheSeason.team[cont] == "S") { theDivision.WinD[18] = TheSeason.VicS[cont] + laLiga3.S; theDivision.CarD[18] = TheSeason.CarS[cont] + laLiga3.CaS; }
if (TheSeason.team[cont] == "T") { theDivision.WinD[19] = TheSeason.VicS[cont] + laLiga3.T; theDivision.CarD[19] = TheSeason.CarS[cont] + laLiga3.CaT; }
if (TheSeason.team[cont] == "U") { theDivision.WinD[20] = TheSeason.VicS[cont] + laLiga3.U; theDivision.CarD[20] = TheSeason.CarS[cont] + laLiga3.CaU; }
if (TheSeason.team[cont] == "V") { theDivision.WinD[21] = TheSeason.VicS[cont] + laLiga3.V; theDivision.CarD[21] = TheSeason.CarS[cont] + laLiga3.CaV; }

if (TheSeason.team[cont] == "W") { theDivision.WinD[22] = TheSeason.VicS[cont] + laLiga2.W; theDivision.CarD[22] = TheSeason.CarS[cont] + laLiga2.CaW; }
if (TheSeason.team[cont] == "X") { theDivision.WinD[23] = TheSeason.VicS[cont] + laLiga2.X; theDivision.CarD[23] = TheSeason.CarS[cont] + laLiga2.CaX; }
if (TheSeason.team[cont] == "Y") { theDivision.WinD[24] = TheSeason.VicS[cont] + laLiga1.Y; theDivision.CarD[24] = TheSeason.CarS[cont] + laLiga1.CY; }
if (TheSeason.team[cont] == "Z") { theDivision.WinD[25] = TheSeason.VicS[cont] + laLiga2.Z; theDivision.CarD[25] = TheSeason.CarS[cont] + laLiga2.CaZ; }
}

Console.WriteLine(" ");
theDivision.Mostrar();
Console.WriteLine("");
Console.ReadKey();

Clasificados losClasificados = new Clasificados();

for (int cont = 0; cont <= 5; cont++){
    losClasificados.Equipos[cont] = theDivision.BestPos[cont];    losClasificados.Victorias[cont] = theDivision.BestPosWin[cont];
    losClasificados.Carreras[cont] = theDivision.BestPosCa[cont];    losClasificados.Lideres[cont] = theDivision.Lider[cont];}
    
losClasificados.Equipos[6] = theDivision.Team[2]; losClasificados.Equipos[7] = theDivision.Team[3]; losClasificados.Equipos[8] = theDivision.Team[6]; losClasificados.Equipos[9] = theDivision.Team[7];

losClasificados.Equipos[10] = theDivision.Team[10]; losClasificados.Equipos[11] = theDivision.Team[11];
losClasificados.Equipos[12] = theDivision.Team[14]; losClasificados.Equipos[13] = theDivision.Team[15]; losClasificados.Equipos[14] = theDivision.Team[16];

losClasificados.Equipos[15] = theDivision.Team[19]; losClasificados.Equipos[16] = theDivision.Team[20];
losClasificados.Equipos[17] = theDivision.Team[21]; losClasificados.Equipos[18] = theDivision.Team[24]; losClasificados.Equipos[19] = theDivision.Team[25];
//--------------------------------------- ----------------------------Victorias---------------------------------------------------- --------------------------
losClasificados.Victorias[6] = theDivision.WinD[2]; losClasificados.Victorias[7] = theDivision.WinD[3]; losClasificados.Victorias[8] = theDivision.WinD[6]; losClasificados.Victorias[9] = theDivision.WinD[7];

losClasificados.Victorias[10] = theDivision.WinD[10]; losClasificados.Victorias[11] = theDivision.WinD[11];
losClasificados.Victorias[12] = theDivision.WinD[14]; losClasificados.Victorias[13] = theDivision.WinD[15]; losClasificados.Victorias[14] = theDivision.WinD[16];

losClasificados.Victorias[15] = theDivision.WinD[19]; losClasificados.Victorias[16] = theDivision.WinD[20];
losClasificados.Victorias[17] = theDivision.WinD[21]; losClasificados.Victorias[18] = theDivision.WinD[24]; losClasificados.Victorias[19] = theDivision.WinD[25];
//--------------------------------------------------------------------Carreras-----------------------------------------------
losClasificados.Carreras[6] = theDivision.CarD[2]; losClasificados.Carreras[7] = theDivision.CarD[3]; losClasificados.Carreras[8] = theDivision.CarD[6]; losClasificados.Carreras[9] = theDivision.CarD[7];

losClasificados.Carreras[10] = theDivision.CarD[10]; losClasificados.Carreras[11] = theDivision.CarD[11];
losClasificados.Carreras[12] = theDivision.CarD[14]; losClasificados.Carreras[13] = theDivision.CarD[15]; losClasificados.Carreras[14] = theDivision.CarD[16];

losClasificados.Carreras[15] = theDivision.CarD[19]; losClasificados.Carreras[16] = theDivision.CarD[20];
losClasificados.Carreras[17] = theDivision.CarD[21]; losClasificados.Carreras[18] = theDivision.CarD[24]; losClasificados.Carreras[19] = theDivision.CarD[25];

losClasificados.Mostrar();
Console.ReadKey();

//--------------------------------------------------------------------------------------------------------------------------
Playoff losPlayoff = new Playoff();
for (int cont = 0; cont <= 5; cont++) { losPlayoff.Clasificados[cont] = losClasificados.Lideres[cont]; }

losPlayoff.Clasificados[6] = losClasificados.Equipos[0]; losPlayoff.Clasificados[7] = losClasificados.Equipos[1];
losPlayoff.Clasificados[8] = losClasificados.Equipos[2]; losPlayoff.Clasificados[9] = losClasificados.Equipos[3];
losPlayoff.Clasificados[10] = losClasificados.Equipos[4]; losPlayoff.Clasificados[11] = losClasificados.Equipos[5];
losPlayoff.Clasificados[12] = losClasificados.Equipos[6]; losPlayoff.Clasificados[13] = losClasificados.Equipos[7];
losPlayoff.Clasificados[14] = losClasificados.Equipos[8]; losPlayoff.Clasificados[15] = losClasificados.Equipos[9];

losPlayoff.Mostrar();
Console.WriteLine("Fin");
