using TMPro;
using UnityEngine;

namespace AlChile
{
    public class PantallaAjustes : MonoBehaviour
    {
        public AudioManager sonido;
        public TMP_Text porcentajeMusica;
        public TMP_Text porcentajeSfx;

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

    
        public void ReiniciarLogros()
        {
            Progreso.Reiniciar();
        }
    }
}
