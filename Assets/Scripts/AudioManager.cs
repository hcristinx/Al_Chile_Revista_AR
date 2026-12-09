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
        public void CambiarVolumenMusica(float valor)
        {
            musica.volume = valor;
        }

        public void CambiarVolumenSfx(float valor)
        {
            efectos.volume = valor;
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
