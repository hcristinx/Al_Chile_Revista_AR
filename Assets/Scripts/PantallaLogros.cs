using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AlChile
{
    public class PantallaLogros : MonoBehaviour
    {
        public TMP_Text resumen;
        public Image barraRelleno;      // la parte naranja de la barra
        public TMP_Text porcentaje;     // texto "70%" a un lado de la barra
        public TMP_Text textoAjolotes;  // "AJOLOTES ENCONTRADOS: 1/2"
        public TMP_Text textoExamen;    // "EXAMEN: MEJOR x/15 - ÚLTIMA y/15"

        // Cada vez que se abre la pantalla de logros se actualiza
        void OnEnable()
        {
            int logros = Progreso.Descubiertos + (Progreso.ExamenAprobado ? 1 : 0);
            int totalLogros = Progreso.TotalPlatillos + 1;      // 10 platillos + el examen
            float avance = logros / (float)totalLogros;          // de 0 a 1

            resumen.text = logros + " de " + totalLogros + " logros desbloqueados";
            porcentaje.text = Mathf.RoundToInt(avance * 100f) + "%";
            textoAjolotes.text = "Ajolotes encontrados: " + Progreso.AjolotesEncontrados + "/" + Progreso.TotalAjolotes;

            if (Progreso.UltimaCalificacion < 0)
                textoExamen.text = "Examen: todavía no lo presentas";
            else
                textoExamen.text = "Examen: mejor " + Progreso.MejorCalificacion + "/15 - última " + Progreso.UltimaCalificacion + "/15";

            // La barra se llena cambiando hasta dónde llega la parte naranja
            barraRelleno.enabled = logros > 0;
            barraRelleno.rectTransform.anchorMax = new Vector2(avance, 1f);
        }
    }
}
