using UnityEngine;

namespace AlChile
{
    // la música le dejamos Play On Awake y Loop activados en el Inspector
    public class AudioManager : MonoBehaviour
    {
        public AudioSource musica;
        public AudioSource efectos;
        public AudioClip clic;
        public AudioClip descubrir;

        // claves de PlayerPrefs de la configuración
        const string ClaveVolumenMusica = "alchile.volumen.musica";
        const string ClaveVolumenEfectos = "alchile.volumen.efectos";
        const string ClaveMusicaActiva = "alchile.musica.activa";
        const string ClaveEfectosActivos = "alchile.efectos.activos";

        void Awake()
        {
            CargarAjustes();
        }

        // Pone el volumen guardado (o 50% si es la primera vez)
        public void CargarAjustes()
        {
            musica.volume = PlayerPrefs.GetFloat(ClaveVolumenMusica, 0.5f);
            efectos.volume = PlayerPrefs.GetFloat(ClaveVolumenEfectos, 0.5f);
            musica.mute = PlayerPrefs.GetInt(ClaveMusicaActiva, 1) == 0;
            efectos.mute = PlayerPrefs.GetInt(ClaveEfectosActivos, 1) == 0;
        }

        public void CambiarVolumenMusica(float valor)
        {
            musica.volume = valor;
            PlayerPrefs.SetFloat(ClaveVolumenMusica, valor);
        }

        public void CambiarVolumenSfx(float valor)
        {
            efectos.volume = valor;
            PlayerPrefs.SetFloat(ClaveVolumenEfectos, valor);
        }

        // Prende o apaga la música
        public void AlternarMusica()
        {
            musica.mute = !musica.mute;
            PlayerPrefs.SetInt(ClaveMusicaActiva, musica.mute ? 0 : 1);
        }

        // Prende o apaga los efectos de sonido
        public void AlternarEfectos()
        {
            efectos.mute = !efectos.mute;
            PlayerPrefs.SetInt(ClaveEfectosActivos, efectos.mute ? 0 : 1);
        }

        public void Clic()
        {
            efectos.PlayOneShot(clic);
        }

        public void Descubrir()
        {
            efectos.PlayOneShot(descubrir);
        }
    }
}
