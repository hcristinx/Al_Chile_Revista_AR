using UnityEngine;

namespace AlChile
{
    public class TargetPlatillo : MonoBehaviour
    {
        [Tooltip("El id del platillo, igual al de su casilla en Logros (por ejemplo: chicatanas)")]
        public string idPlatillo;

        [Tooltip("Márcalo si este target es el título de la portada (no es un platillo)")]
        public bool esTitulo;

        [Tooltip("La ficha que se muestra al encontrar este platillo (Canvas/VistaAR/Fichas)")]
        public GameObject ficha;

        public VistaAR vista;

        // On Target Found
        public void Encontrado()
        {
            if (esTitulo)
            {
                vista.MostrarTitulo(true);
                return;
            }
            bool nuevo = Progreso.Descubrir(idPlatillo);
            vista.MostrarFicha(ficha, nuevo);
        }

        // On Target Lost
        public void Perdido()
        {
            if (esTitulo) vista.MostrarTitulo(false);
            else vista.DejarDeVer();
        }
    }
}
