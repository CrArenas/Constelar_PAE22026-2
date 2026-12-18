# Constelar (PAE 2026-2)

App VR educativa en Unity 6000.3.21f1 (URP, XR Interaction Toolkit, OpenXR; objetivo Meta Quest). El `README.md` describe el alcance y las mecánicas; `docs/Manual técnico - Constelar.md` es la referencia técnica. Léelos antes de tocar una sala.

El nombre visible es **Constelar**; el código y el namespace siguen siendo `TeatroCelestial`. No los renombres.

## Cómo se trabaja

- Unity se controla desde Claude con el MCP de Unity (skill `unity-mcp-orchestrator`); los modelos 3D salen de Blender con su MCP.
- **Con Unity en Play Mode no se editan escenas**: los cambios se pierden. Pide al usuario que detenga Play antes de conectar cosas.
- Tras entrar o salir de Play, o recompilar, el MCP se desconecta unos segundos: espera a que aparezca un `bridge-*.json` en `~/.unity/mcp/connections` antes de volver a llamarlo.

## Cómo verificar un cambio

1. La consola de Unity queda sin errores de compilación.
2. El flujo se prueba **por código** en Play: botones con `onClick.Invoke()`, fichas encajadas con `XRInteractionManager.SelectEnter` sobre una **copia** de la ficha del cofre, relaciones con `RetoRelaciones.Intentar(copia, conector)`.
3. Lo táctil (agarre, vibración, rayo real) solo se valida en el visor: díselo al usuario en vez de darlo por probado.

## Estructura y reglas

- Escenas: `Assets/Scenes/SampleScene.unity` (lobby) y `Assets/Scenes/Sala_BasesDeDatos.unity`.
- Scripts reutilizables en `Assets/Scripts/Core/` (fader, portales, paneles, resaltado, guía, locomoción); los de cada sala en `Assets/Scripts/<Sala>/`. Una sala nueva reutiliza `Core`.
- La velocidad de locomoción vive solo en `Assets/Settings/ConfiguracionLocomocion.asset` (1,8 m/s).
- Toda escena nueva lleva su propio `XR Interaction Simulator` con `LocomocionTecladoSimulador`; la instanciación automática del simulador queda apagada.
- `ScreenFader` va pegado a la cámara (compatible con single-pass instanced).
- Las mecánicas y modelos de una sala nueva salen primero de su PDF de funcionamiento en la carpeta de Drive de la PAE, no de la imaginación.

## Trampas conocidas

La lista completa está en la memoria del vault, `Claude/Memoria-proyectos/PAE2026-2/pae2026-gotchas-unity.md`. Las que más cuestan:

- Si algo "atraviesa" paredes en el simulador, WASD está moviendo la cabeza y no el cuerpo.
- Si algo "titila", es z-fighting del FBX, no una textura.
- Unity reescribe solo `SampleScene.scenetemplate` y `OpenXRPackageSettings.asset`: esos cambios se suben como `chore`, aparte.

## Git

Repo `CrArenas/Constelar_PAE22026-2`, rama `main`. Commits convencionales en inglés; docs en español.
