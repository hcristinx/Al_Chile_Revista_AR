using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AlChile
{
    // Ventana de configuración: volumen, música y efectos sí/no, y el nombre del jugador
    public class PantallaAjustes : MonoBehaviour
    {
        public AudioManager sonido;
        public Slider sliderMusica;
        public Slider sliderSfx;
        public TMP_Text porcentajeMusica;
        public TMP_Text porcentajeSfx;
        public TMP_Text textoMusica;    // "MÚSICA: ENCENDIDA" / "MÚSICA: APAGADA"
        public TMP_Text textoEfectos;   // "EFECTOS: ENCENDIDOS" / "EFECTOS: APAGADOS"
        public TMP_Text textoJugador;   // "JUGADOR: CRIS"

        // Cada vez que se abre la ventana muestra lo que está guardado
        void OnEnable()
        {
            MostrarMusica();
            MostrarEfectos();
            textoJugador.text = "Jugador: " + PlayerPrefs.GetString("nombre", "sin nombre");
        }

        // Al cerrar la ventana se guarda la configuración
        void OnDisable()
        {
            PlayerPrefs.Save();
        }

        public void CambiarMusica(float valor)
        {
            sonido.CambiarVolumenMusica(valor);
            porcentajeMusica.text = Mathf.RoundToInt(valor * 100f) + "%";
        }

        public void CambiarSfx(float valor)
        {
            sonido.CambiarVolumenSfx(valor);
            porcentajeSfx.text = Mathf.RoundToInt(valor * 100f) + "%";
        }

        // Botón "MÚSICA: ENCENDIDA / APAGADA"
        public void AlternarMusica()
        {
            sonido.AlternarMusica();
            MostrarMusica();
        }

        // Botón "EFECTOS: ENCENDIDOS / APAGADOS"
        public void AlternarEfectos()
        {
            sonido.AlternarEfectos();
            MostrarEfectos();
        }

        // Si está apagada, la barra y el porcentaje se ven en 0
        void MostrarMusica()
        {
            float valor = sonido.musica.volume;
            if (sonido.musica.mute)
            {
                valor = 0f;
                textoMusica.text = "Música: apagada";
            }
            else
            {
                textoMusica.text = "Música: encendida";
            }
            sliderMusica.SetValueWithoutNotify(valor);   // sin avisar, para no guardar el 0 como volumen
            sliderMusica.interactable = !sonido.musica.mute;
            porcentajeMusica.text = Mathf.RoundToInt(valor * 100f) + "%";
        }

        void MostrarEfectos()
        {
            float valor = sonido.efectos.volume;
            if (sonido.efectos.mute)
            {
                valor = 0f;
                textoEfectos.text = "Efectos: apagados";
            }
            else
            {
                textoEfectos.text = "Efectos: encendidos";
            }
            sliderSfx.SetValueWithoutNotify(valor);
            sliderSfx.interactable = !sonido.efectos.mute;
            porcentajeSfx.text = Mathf.RoundToInt(valor * 100f) + "%";
        }

        public void ReiniciarLogros()
        {
            Progreso.Reiniciar();
        }
    }
}
