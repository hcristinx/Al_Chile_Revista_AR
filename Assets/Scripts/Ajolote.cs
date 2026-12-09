using TMPro;
using UnityEngine;

namespace AlChile
{
    public class Ajolote : MonoBehaviour
    {
        public string id = "creditos";      // "creditos" o "examen"
        public GameObject ventana;          // la ventanita flotante
        public TMP_Text textoVentana;

        void OnEnable()
        {
            // Para q no reaparezca
            if (Progreso.AjoloteEncontrado(id)) gameObject.SetActive(false);
        }

        // Lo llama el OnClick del ajolote
        public void Encontrar()
        {
            Progreso.EncontrarAjolote(id);
            textoVentana.text = "¡Encontraste al ajolote!\n+300 pts\nAjolotes encontrados " +
                                Progreso.AjolotesEncontrados + "/" + Progreso.TotalAjolotes;
            ventana.SetActive(true);
            gameObject.SetActive(false);
        }
    }
}
