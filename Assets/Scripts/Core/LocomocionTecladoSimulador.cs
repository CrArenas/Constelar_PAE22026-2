#if UNITY_EDITOR || UNITY_STANDALONE
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;

namespace TeatroCelestial
{
    /// <summary>
    /// Solo para probar en PC con el XR Interaction Simulator: WASD alimenta el joystick de movimiento
    /// (la misma locomoción que en el visor, con colisión y escalones) en vez de mover la cabeza rastreada,
    /// que atraviesa la geometría. Va en el GameObject del simulador; en builds de visor (Android) no existe.
    /// </summary>
    public class LocomocionTecladoSimulador : MonoBehaviour
    {
        ContinuousMoveProvider movimiento;
        XRInputValueReader.InputSourceMode modoOriginal;

        void OnEnable()
        {
            movimiento = FindAnyObjectByType<ContinuousMoveProvider>();
            if (movimiento == null)
                return;
            modoOriginal = movimiento.leftHandMoveInput.inputSourceMode;
            movimiento.leftHandMoveInput.inputSourceMode = XRInputValueReader.InputSourceMode.ManualValue;
        }

        void OnDisable()
        {
            if (movimiento == null)
                return;
            movimiento.leftHandMoveInput.manualValue = Vector2.zero;
            movimiento.leftHandMoveInput.inputSourceMode = modoOriginal;
        }

        void Update()
        {
            var kb = Keyboard.current;
            if (movimiento == null || kb == null)
                return;
            var v = new Vector2(
                (kb.dKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed ? 1f : 0f),
                (kb.wKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed ? 1f : 0f));
            movimiento.leftHandMoveInput.manualValue = Vector2.ClampMagnitude(v, 1f);
        }
    }
}
#endif
