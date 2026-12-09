using TMPro;
using UnityEngine;

namespace AlChile
{
    // UI encima de la cámara: marco, caja de abajo, consejo, mensaje del título y las fichas de los platillos.
    public class VistaAR : MonoBehaviour
    {
        public ControladorAR controlador;

        [Header("Escaneo")]
        public GameObject marco;         
        public TMP_Text estado;          
        public TMP_Text contador;

        [Header("Mensajes")]
        public GameObject cajaEstado;    // "Apunta a una foto de la revista"
        public GameObject consejo;       
        public GameObject mensajeTitulo; // "¡Es el título de la mejor revista de México!"
        public float segundosParaConsejo = 6f;

        GameObject fichaAbierta;         // la ficha que se está viendo 
        bool viendoPlatillo;
        bool viendoTitulo;
        float tiempoSinPlatillo;

        void OnEnable()
        {
            Contar();
            if (fichaAbierta != null)
                {
                    fichaAbierta.SetActive(false);
                }  
            fichaAbierta = null;
            viendoPlatillo = false;
            viendoTitulo = false;
            tiempoSinPlatillo = 0f;
            mensajeTitulo.SetActive(false);
            MostrarConsejo(false);
            Marco(true);
        }

        void Contar()
        {
            contador.text = Progreso.Descubiertos + "/" + Progreso.TotalPlatillos + " descubiertos";
        }

        void Update()
        {
            bool camaraLista = controlador.listo;
            if (!camaraLista || viendoPlatillo || viendoTitulo || fichaAbierta != null)
            {
                tiempoSinPlatillo = 0f;
                MostrarConsejo(false);
                return;
            }
            tiempoSinPlatillo += Time.deltaTime;
            if (tiempoSinPlatillo >= segundosParaConsejo) MostrarConsejo(true);
        }

        public void MostrarFicha(GameObject ficha, bool nuevo)
        {
            if (!isActiveAndEnabled) return;
            viendoPlatillo = true;
            Contar();   // el contador se actualiza al encontrar un platillo
            if (fichaAbierta != null) fichaAbierta.SetActive(false);   // cierra la anterior
            fichaAbierta = ficha;
            ficha.SetActive(true);
            var sello = ficha.transform.Find("Zona/Panel/SelloNuevo");
            if (sello != null) sello.gameObject.SetActive(nuevo);
            Marco(false);

        }

        public void DejarDeVer()
        {
            // La ficha se queda abierta para que se pueda terminar de leer.
            viendoPlatillo = false;
            if (fichaAbierta == null) Marco(true);
        }

        public void MostrarTitulo(bool visible)
        {
            if (!isActiveAndEnabled) return;
            viendoTitulo = visible;
            mensajeTitulo.SetActive(visible);
            cajaEstado.SetActive(!visible);
        }

        public void CerrarFicha()
        {
            if (fichaAbierta != null) fichaAbierta.SetActive(false);
            fichaAbierta = null;
            Marco(true);
            if (estado != null) estado.text = "Apunta a otra foto de la revista";
        }


        void MostrarConsejo(bool mostrar)
        {
            consejo.SetActive(mostrar);
            cajaEstado.SetActive(!mostrar && !viendoTitulo);
        }

        void Marco(bool v)
        {
            if (marco != null) marco.SetActive(v);
        }
    }
}
