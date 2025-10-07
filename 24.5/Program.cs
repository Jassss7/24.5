// See https://aka.ms/new-console-template for more information
using _24._5;

Console.WriteLine("Inserisci nome,cognome,inirizzo,email,telefono");
string dato = Console.ReadLine();
string[] dati = dato.Split(',');
utente Amico = new utente(dati[0], dati[1], dati[2], dati[3], dati[4]);

Console.WriteLine(Amico.ToString());