using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;

namespace TeatroCelestial
{
    /// <summary>Aplica la configuración de locomoción compartida al XR Origin de la escena.</summary>
    public class AplicarLocomocion : MonoBehaviour
    {
        [SerializeField] ConfiguracionLocomocion configuracion;

        void Awake()
        {
            foreach (var m in GetComponentsInChildren<ContinuousMoveProvider>(true))
                m.moveSpeed = configuracion.velocidadMovimiento;
        }
    }
}
