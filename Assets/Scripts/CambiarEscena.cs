using UnityEngine;
using UnityEngine.SceneManagement;

namespace AlChile
{
    // Lo usan los botones (OnClick) para pasar de una escena a otra.
    // Las escenas deben estar en File > Build Profiles > Scene List.
    public class CambiarEscena : MonoBehaviour
    {
        public void Ir(string escena)
        {
            SceneManager.LoadScene(escena);
        }
    }
}
