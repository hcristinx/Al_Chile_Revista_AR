using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AlChile
{
    public class CasillaLogro : MonoBehaviour
    {
        [Header("Logro")]
        public string id;           // id del platillo (por ejemplo: chicatanas)
        public string titulo;       // "Chicatanas"
        public string detalle;      // la región del platillo
        public bool esExamen;       

        [Header("Partes de la casilla")]
        public Image relleno;
        public Image contorno;      // el trofeo
        public TMP_Text numero;    
        public TMP_Text nombre;
        public TMP_Text estado;

        [Header("Colores desbloqueado")]
        public Color fondoDesbloqueado;
        public Color trofeoDesbloqueado;
        public Color colorNumero;
        public Color colorTexto;
        public Color colorEstado;

        [Header("Colores bloqueado")]
        public Color fondoBloqueado;
        public Color trofeoBloqueado;
        public Color colorBloqueado;

        void OnEnable()
        {
            bool desbloqueado = esExamen ? Progreso.ExamenAprobado : Progreso.Descubierto(id);

            if (desbloqueado)
            {
                relleno.color = fondoDesbloqueado;
                contorno.color = trofeoDesbloqueado;
                nombre.text = titulo;
                nombre.color = colorTexto;
                numero.color = colorNumero;
                estado.text = detalle.ToUpper();
                estado.color = colorEstado;
            }
            else
            {
                relleno.color = fondoBloqueado;
                contorno.color = trofeoBloqueado;
                nombre.text = "?";
                nombre.color = colorBloqueado;
                numero.color = colorBloqueado;
                estado.text = "BLOQUEADO";
                estado.color = colorBloqueado;
            }
        }
    }
}
