using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AlChile
{
    // Examen de opción múltiple: 15 preguntas, se aprueba con 10 correctas.
    public class Examen : MonoBehaviour
    {
        [System.Serializable]
        public class Pregunta
        {
            [TextArea] public string texto;
            public string[] opciones = new string[4];
            [Tooltip("0 = A, 1 = B, 2 = C, 3 = D")]
            public int correcta;
        }

        public List<Pregunta> preguntas = new List<Pregunta>();
        public int minimoParaAprobar = 10;

        [Header("Ajolote escondido")]
        public GameObject ajolote;
        public int preguntaDelAjolote = 8;

        [Header("Paneles")]
        public GameObject panelInicio;
        public GameObject panelPreguntas;
        public GameObject panelResultado;
        public TMP_Text textoCalificaciones;   // "MEJOR: x/15   ÚLTIMA: y/15" en el inicio

        [Header("Preguntas")]
        public TMP_Text textoNumero;      // "PREGUNTA 1 DE 15"
        public TMP_Text textoCorrectas;   // "CORRECTAS: 0/15"
        public TMP_Text textoPregunta;
        public Button[] botones = new Button[4];
        public TMP_Text[] textosBotones = new TMP_Text[4];
        public Sprite spriteNormal;       // recuadro naranja
        public Sprite spriteCorrecta;     // recuadro verde
        public Sprite spriteIncorrecta;   // recuadro rojo

        [Header("Resultado")]
        public Image fondoResultado;
        public TMP_Text textoMensaje;
        public TMP_Text textoCalificacion;
        public TMP_Text textoEstadisticas;  // correctas, incorrectas y porcentaje
        public TMP_Text textoDetalle;
        public Color verdeClaro;          // fondo si aprueba
        public Color rojoClaro;           // fondo si no aprueba

        [Header("Sonido")]
        public AudioManager sonido;

        int actual;
        int correctas;
        bool esperando;

        void OnEnable() { MostrarInicio(); }
        void OnDisable() { CancelInvoke(); }

        public void MostrarInicio()
        {
            panelInicio.SetActive(true);
            panelPreguntas.SetActive(false);
            panelResultado.SetActive(false);
            MostrarCalificaciones();
        }

        void MostrarCalificaciones()
        {
            if (textoCalificaciones == null) return;
            int total = preguntas.Count;
            if (Progreso.UltimaCalificacion < 0)
                textoCalificaciones.text = "Todavía no lo has presentado";
            else
                textoCalificaciones.text = "Mejor: " + Progreso.MejorCalificacion + "/" + total
                                         + "     Última: " + Progreso.UltimaCalificacion + "/" + total;
        }

        // Botón "Comenzar" e "Intentar de nuevo"
        public void Comenzar()
        {
            actual = 0;
            correctas = 0;
            panelInicio.SetActive(false);
            panelResultado.SetActive(false);
            panelPreguntas.SetActive(true);
            MostrarPregunta();
        }

        void MostrarPregunta()
        {
            var p = preguntas[actual];
            textoNumero.text = "PREGUNTA " + (actual + 1) + " DE " + preguntas.Count;
            textoCorrectas.text = "CORRECTAS: " + correctas + "/" + preguntas.Count;
            textoPregunta.text = p.texto;
            if (ajolote != null) ajolote.SetActive(actual + 1 == preguntaDelAjolote);
            string[] letras = { "A", "B", "C", "D" };
            for (int i = 0; i < botones.Length; i++)
            {
                textosBotones[i].text = letras[i] + ") " + p.opciones[i];
                botones[i].image.sprite = spriteNormal;
            }
            esperando = false;
        }

        // La llaman los 4 botones OnClick con su número 0 = A, 1 = B, 2 = C, 3 = D.
        public void Responder(int opcion)
        {
            if (esperando) return;
            esperando = true;

            if (opcion == preguntas[actual].correcta)
            {
                correctas++;
                botones[opcion].image.sprite = spriteCorrecta;
                sonido.Descubrir();
            }
            else
            {
                botones[opcion].image.sprite = spriteIncorrecta;
            }

            textoCorrectas.text = "CORRECTAS: " + correctas + "/" + preguntas.Count;
            Invoke(nameof(Siguiente), 1.2f);   // espera un poco para que se vea el color
        }

        void Siguiente()
        {
            actual++;
            if (actual < preguntas.Count) MostrarPregunta();
            else MostrarResultado();
        }

        void MostrarResultado()
        {
            panelPreguntas.SetActive(false);
            panelResultado.SetActive(true);

            int total = preguntas.Count;
            int incorrectas = total - correctas;
            int porcentaje = Mathf.RoundToInt(correctas * 100f / total);
            bool aprobado = correctas >= minimoParaAprobar;

            fondoResultado.color = aprobado ? verdeClaro : rojoClaro;
            textoCalificacion.text = correctas + "/" + total;
            textoEstadisticas.text = "Correctas: " + correctas + "\nIncorrectas: " + incorrectas + "\nPorcentaje: " + porcentaje + "%";
            Progreso.GuardarCalificacion(correctas);   // se guarda aunque no apruebe

            if (aprobado)
            {
                textoMensaje.text = "¡APROBASTE!";
                Progreso.AprobarExamen();
            }
            else
            {
                textoMensaje.text = "NO APROBASTE";
            }

            // Mensaje según cuántas tuvo bien
            if (correctas == total)
                textoDetalle.text = "¡Perfecto! Eres todo un Maestro Al Chile. Desbloqueaste un nuevo logro.";
            else if (correctas >= 13)
                textoDetalle.text = "¡Excelente! Conoces muy bien la revista. Desbloqueaste un nuevo logro.";
            else if (aprobado)
                textoDetalle.text = "¡Bien hecho! Aprobaste y desbloqueaste un logro, pero aún puedes repasar algunas fichas.";
            else if (correctas >= 6)
                textoDetalle.text = "¡Casi lo logras! Necesitas " + minimoParaAprobar + " correctas. Repasa las fichas e inténtalo de nuevo.";
            else
                textoDetalle.text = "Te falta explorar la revista. Escanea los platillos, lee sus fichas y vuelve a intentarlo.";
        }
    }
}
