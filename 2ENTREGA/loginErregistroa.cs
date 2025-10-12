using System;
using System.IO;

namespace _2ENTREGA
{
    public static class loginErregistroa
    {
        public static void ErregistroaGorde(string erabiltzailea)
        {
            string fitxategia = @"C:\Users\aranz\Desktop\Login-Erregistroak.txt";
            string lerroa = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - Erabiltzailea: {erabiltzailea} saioa hasi du";
            try
            {
                File.AppendAllText(fitxategia, lerroa + Environment.NewLine);
            }
            catch (Exception ex)
            {

            }
        }
    }
}