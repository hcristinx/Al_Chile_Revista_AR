using TMPro;
using UnityEngine;

namespace AlChile
{
    // Escena Inicio: guarda el nombre (campoNombre y textoBienvenida).
    // Escena Revista: lo muestra en el "Hola, ..." del menú (textoNombre).
    public class Saludo : MonoBehaviour
    {
        public TMP_InputField campoNombre;
        public TMP_Text textoNombre;       // "Hola, ..." del menú (solo en Revista)
        public TMP_Text textoBienvenida;   // título de la ventana de bienvenida (solo en Inicio)

        void Start()
        {
            string nombre = PlayerPrefs.GetString("nombre", "");
            if (nombre != "" && textoNombre != null) textoNombre.text = nombre;
        }

        public void GuardarNombre()
        {
            string nombre = campoNombre.text.Trim();
            if (nombre == "") nombre = "amig@";
            PlayerPrefs.SetString("nombre", nombre);
            PlayerPrefs.Save();
            textoBienvenida.text = "¡Bienvenid@, " + nombre + "!";
        }
    }
}
