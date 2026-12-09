using TMPro;
using UnityEngine;
using Vuforia;

namespace AlChile
{
    public class ControladorAR : MonoBehaviour
    {
        public TMP_Text estado;             // texto de la caja de abajo de la vista AR
        [HideInInspector] public bool listo; // se pone en true sola cuando la cámara ya está lista

        bool encendiendo;

        public void Activar()
        {
            if (!VuforiaApplication.Instance.IsInitialized)
            {
                if (!encendiendo)
                {
                    encendiendo = true;
                    estado.text = "Encendiendo la cámara…";
                    VuforiaApplication.Instance.Initialize();
                }
            }
            else
            {
                VuforiaBehaviour.Instance.enabled = true;
            }
        }

        // Lo llama el botón de regresar (OnClick), apaga la cámara para ahorrar batería
        public void Desactivar()
        {
            if (VuforiaBehaviour.Instance != null) VuforiaBehaviour.Instance.enabled = false;
        }

        // Revisa si la cámara ya está encendida para cambiar el texto de la caja.
        void Update()
        {
            bool encendida = VuforiaApplication.Instance.IsRunning
                             && VuforiaBehaviour.Instance != null
                             && VuforiaBehaviour.Instance.enabled;
            if (encendida && !listo) estado.text = "Apunta a una foto de la revista";
            listo = encendida;
        }
    }
}
