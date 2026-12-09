using TMPro;
using UnityEngine;

namespace AlChile
{
    public class Saludo : MonoBehaviour
    {
        public TMP_InputField campoNombre;
        public TMP_Text textoNombre;

        void Start()
        {
            string nombre = PlayerPrefs.GetString("nombre", "");
            if (nombre != "") textoNombre.text = nombre;
        }

        public void GuardarNombre()
        {
            string nombre = campoNombre.text.Trim();
            if (nombre == "") nombre = "amig@";
            PlayerPrefs.SetString("nombre", nombre);
            textoNombre.text = nombre;
        }
    }
}
