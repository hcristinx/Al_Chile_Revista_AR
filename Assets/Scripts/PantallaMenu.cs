using TMPro;
using UnityEngine;

namespace AlChile
{
    // Menú: cuántos platillos van y el botón de examen cuando ya escaneaste los 10
    public class PantallaMenu : MonoBehaviour
    {
        public TMP_Text contador;
        public GameObject botonExamen;

        // Cada vez que se abre el menú se actualiza
        void OnEnable()
        {
            int descubiertos = Progreso.Descubiertos;
            contador.text = descubiertos + "/" + Progreso.TotalPlatillos;
            botonExamen.SetActive(descubiertos >= Progreso.TotalPlatillos);
        }

        // Botón "Sí" de Reiniciar experiencia: borra TODO (nombre, volumen, progreso, examen y logros)
        public void ReiniciarExperiencia()
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
        }

        // Botón "Salir"
        public void Salir()
        {
            Application.Quit();
        }
    }
}
