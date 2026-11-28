using UnityEngine;
using UnityEngine.InputSystem;

namespace TeatroCelestial
{
    /// <summary>
    /// Con el botón de menú del control izquierdo (o la tecla H en el simulador de PC) vuelve a mostrar
    /// la última explicación del panel de la escena.
    /// </summary>
    public class ReabrirInstrucciones : MonoBehaviour
    {
        [SerializeField] PanelInstruccion panel;

        InputAction accion;

        void OnEnable()
        {
            accion = new InputAction("Reabrir instrucciones", InputActionType.Button);
            accion.AddBinding("<XRController>{LeftHand}/{MenuButton}");
#if UNITY_EDITOR || UNITY_STANDALONE
            accion.AddBinding("<Keyboard>/h");
#endif
            accion.performed += Reabrir;
            accion.Enable();
        }

        void OnDisable()
        {
            accion.performed -= Reabrir;
            accion.Dispose();
        }

        void Reabrir(InputAction.CallbackContext _) => panel.Reabrir();
    }
}
