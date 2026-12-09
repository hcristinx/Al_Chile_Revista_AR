using UnityEngine;

namespace AlChile
{
    // Guarda el avance del jugador en PlayerPrefs (se queda guardado aunque se cierre la app)
    public static class Progreso
    {
        public const int TotalPlatillos = 10;
        public const int TotalAjolotes = 2;    

        const string PrefijoLogro = "alchile.logro.";
        const string ClaveDescubiertos = "alchile.descubiertos";
        const string ClaveExamen = "alchile.examen";
        const string PrefijoAjolote = "alchile.ajolote.";
        const string ClaveAjolotes = "alchile.ajolotes";
        const string ClaveUltima = "alchile.examen.ultima";
        const string ClaveMejor = "alchile.examen.mejor";



        public static bool Descubierto(string id) => PlayerPrefs.GetInt(PrefijoLogro + id, 0) == 1;

        // contador que sube con cada platillo nuevo
        public static int Descubiertos => PlayerPrefs.GetInt(ClaveDescubiertos, 0);

        // Devuelve true si es la primera vez que se descubre.
        public static bool Descubrir(string id)
        {
            if (Descubierto(id)) return false;
            PlayerPrefs.SetInt(PrefijoLogro + id, 1);
            PlayerPrefs.SetInt(ClaveDescubiertos, Descubiertos + 1);
            PlayerPrefs.Save();
            return true;
        }


        public static bool ExamenAprobado => PlayerPrefs.GetInt(ClaveExamen, 0) == 1;

        public static void AprobarExamen()
        {
            PlayerPrefs.SetInt(ClaveExamen, 1);
            PlayerPrefs.Save();
        }

        public static int UltimaCalificacion => PlayerPrefs.GetInt(ClaveUltima, -1);
        public static int MejorCalificacion => PlayerPrefs.GetInt(ClaveMejor, -1);

        public static void GuardarCalificacion(int correctas)
        {
            PlayerPrefs.SetInt(ClaveUltima, correctas);
            if (correctas > MejorCalificacion) PlayerPrefs.SetInt(ClaveMejor, correctas);
            PlayerPrefs.Save();
        }

        //ajolotitos

        public static bool AjoloteEncontrado(string id) => PlayerPrefs.GetInt(PrefijoAjolote + id, 0) == 1;

        public static int AjolotesEncontrados => PlayerPrefs.GetInt(ClaveAjolotes, 0);

        public static void EncontrarAjolote(string id)
        {
            if (AjoloteEncontrado(id)) return;
            PlayerPrefs.SetInt(PrefijoAjolote + id, 1);
            PlayerPrefs.SetInt(ClaveAjolotes, AjolotesEncontrados + 1);
            PlayerPrefs.Save();
        }

        // Borra todo lo guardado, menos el nombre del saludo.
        public static void Reiniciar()
        {
            string nombre = PlayerPrefs.GetString("nombre", "");
            PlayerPrefs.DeleteAll();
            PlayerPrefs.SetString("nombre", nombre);
            PlayerPrefs.Save();
        }
    }
}
