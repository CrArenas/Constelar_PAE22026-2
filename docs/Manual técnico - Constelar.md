# Manual técnico · Constelar

Este documento describe cómo está construida Constelar, cómo se instala, compila y configura, y cómo se amplía con nuevas salas. Es para desarrolladores y para quien mantenga el proyecto. El funcionamiento de cada script se explica en *Explicación del código - Constelar*.

> **Nombre:** la aplicación se llama **Constelar** (`productName`). El código y el namespace (`TeatroCelestial`) conservan el nombre interno del proyecto, *Teatro Celestial*. El repositorio se llama `Constelar_PAE22026-2`.

---

## 1. Ficha técnica

| Elemento | Valor |
|---|---|
| Motor | Unity **6000.3.21f1** |
| Render | Universal Render Pipeline 17.3 (espacio de color lineal) |
| XR | OpenXR 1.17.1 con perfiles Meta Quest (`com.unity.xr.meta-openxr` 2.5.1) y Android XR (`com.unity.xr.androidxr-openxr` 1.3.1), XR Management 4.6 |
| Interacción | XR Interaction Toolkit **3.5.1**, XR Hands 1.8.1, Input System 1.20 |
| Plataforma objetivo | Android (Meta Quest): IL2CPP, ARM64, API mínima y objetivo 34 |
| Prueba en PC | XR Interaction Simulator (muestra de XRI 3.5.1) |
| Contorno de resaltado | Free Outline / Linework Lite, embebido en `Packages/dev.ameye.linework-lite` |
| Grabación de video | Unity Recorder 5.1.8 (`com.unity.recorder`), solo en el editor |
| Lenguaje | C# (namespaces `TeatroCelestial`, `TeatroCelestial.BasesDeDatos` y `TeatroCelestial.Demo`) |
| Repositorio | `CrArenas/Constelar_PAE22026-2`, rama `main` |

---

## 2. Arquitectura

La aplicación está hecha de **escenas independientes** unidas por portales. Cada escena trae su propio rig XR, su simulador y sus sistemas. Entre escenas solo persisten la música (`MusicaAmbiente`) y el sonido del portal que se está cruzando.

```
SampleScene (lobby)  ──portal rojo──▶  Sala_BasesDeDatos
        ▲                                     │
        └──── portal dorado o botón final ────┘
```

El código está dividido en dos capas, más una carpeta de apoyo para grabar el video:

| Capa | Carpeta | Contenido |
|---|---|---|
| **Core** | `Assets/Scripts/Core/` | Piezas reutilizables en cualquier sala: fundidos, portales, paneles de instrucciones, rótulos, resaltado, faro guía, locomoción, música, información al apuntar y secretos. **No depende de ninguna sala.** |
| **Sala** | `Assets/Scripts/SalaBasesDeDatos/` | Reglas y mecánicas propias de Bases de Datos I: fichas tipadas, huecos, tablas, conectores FK/PK, puentes de luz, cofre y el flujo de fases. Depende de Core. |
| **Demo** | `Assets/Scripts/Demo/` | `RecorridoAutomatico`: juega la partida completa sola para grabar el video del recorrido (ver 5.5). No está en ninguna escena y nada del juego depende de ella. |

**Contenido sin código.** Los textos de los paneles son *ScriptableObjects* (`FaseInstruccion`). Los ajustes de juego son *assets* (`ConfiguracionLocomocion`). Los datos del reto (nombres de columna, tipos y relaciones válidas) se editan en el inspector de la escena.

### 2.1 Flujo de la sala de Bases de Datos

`FlujoSala` es una máquina de estados con las fases `Intro → Tablas → Relaciones ⇄ Corrección → Cierre`:

1. **Intro:** muestra el panel del reto y luego el de la Fase 1.
2. **Tablas:** habilita el cofre. Cada `TablaReto` avisa cuando sus huecos (`SocketAtributo`) están llenos. Con las cinco completas, bloquea las fichas, hace un parpadeo hasta `PuntoInicio` y abre el panel de la Fase 2.
3. **Relaciones:** habilita los conectores FK. `RetoRelaciones` valida cada intento contra la lista de relaciones correctas y emite `Completado` o `Fallo(error, origen, destino)`.
4. **Corrección:** ante un fallo, bloquea los conectores, hace un parpadeo hasta `PuntoCentro` y muestra el panel de corrección según el tipo de error. Al cerrarlo vuelve a *Relaciones*.
5. **Cierre:** ejecuta la `Celebracion` (telón y reflectores) y muestra el resumen con tiempo, errores y secretos. Su botón vuelve al lobby.

Mientras tanto, `ActualizarGuia` decide qué se resalta y a dónde apunta el faro, según la fase y lo que el jugador tenga en la mano.

---

## 3. Estructura del proyecto

```
Assets/
├─ Scenes/                 SampleScene (lobby) · Sala_BasesDeDatos
├─ Scripts/
│  ├─ Core/                Piezas reutilizables
│  ├─ Demo/                Recorrido automático para el video
│  ├─ Lobby/Instrucciones/ Panel de bienvenida
│  └─ SalaBasesDeDatos/    Mecánicas de la sala + Instrucciones/ (paneles)
├─ Models/                 Teatro (lobby) · BasesDeDatos (sala, kits y la malla corregida del cofre)
├─ Prefabs/                Portales · UI/PanelInstruccion
├─ Audio/                  BasesDeDatos (efectos) · Portales (zumbido y cruce) · Musica
├─ Textures/               Instrucciones · Libros · Portales (vistas previas)
├─ Resources/Placa/        Sprites de las placas de los rótulos
├─ Materials/              BasesDeDatos (puentes, faro, libros, cristal) · Portales
├─ Shaders/                ScreenFade · Resalte
└─ Settings/               ConfiguracionLocomocion · ResaltadoOutline · presets URP
docs/                      Manuales (Markdown y PDF) e imágenes
Modelos Blender/           Fuentes .blend del lobby
Packages/dev.ameye.linework-lite/   Free Outline (embebido)
```

---

## 4. Instalación y ejecución

1. Instala **Unity Hub** y el editor **6000.3.21f1** con el módulo *Android Build Support* (incluye OpenJDK y el SDK/NDK).
2. Clona el repositorio y ábrelo desde Unity Hub. La primera importación tarda varios minutos.
3. Abre `Assets/Scenes/SampleScene.unity` y presiona **Play**. Se juega con el XR Interaction Simulator (controles en el *Manual de usuario*).
4. Para probar solo la sala, abre `Sala_BasesDeDatos.unity` directamente.

### 4.1 Compilar para Meta Quest

1. *File → Build Profiles* → **Android** → *Switch Platform*.
2. Comprueba que en *Scene List* estén `SampleScene` (índice 0) y `Sala_BasesDeDatos` (índice 1).
3. En *Project Settings → XR Plug-in Management → Android*, **OpenXR** debe estar activo con el perfil de controles de Meta Quest.
4. Conecta el visor en modo desarrollador y elige *Build And Run*.

> Se ha probado sobre todo en el editor con el simulador. Antes de una entrega, compila y prueba en el visor: agarre real, vibración y legibilidad de las placas.

---

## 5. Configuración relevante

### 5.1 Capas

| Nombre | Tipo | Uso |
|---|---|---|
| `Informativo` (capa física 6) | Layer | Colisionadores que solo existen para que el rayo los detecte: los tramos de los puentes de luz y los cristales secretos. **No choca con ninguna capa** (matriz de colisiones), así que no estorba al jugador ni a las fichas. Los rayos de la sala (`CurveInteractionCaster` de los cuatro Near-Far Interactor) la incluyen en su `raycastMask`. |
| `Ignore Raycast` | Layer | Zonas de teletransporte de los portales. |
| `Resaltado` | Rendering Layer | Lo que entra en esta capa recibe el contorno de Free Outline. La maneja `Resaltable`. |

### 5.2 Ajustes en assets

| Asset | Qué controla |
|---|---|
| `Assets/Settings/ConfiguracionLocomocion.asset` | Velocidad de movimiento (1,8 m/s), leída por todas las escenas. |
| `Assets/Settings/ResaltadoOutline.asset` | Color y grosor del contorno. |
| `Assets/Scripts/**/Instrucciones/*.asset` | Textos e imágenes de cada panel. Admiten marcadores (ver 5.3). |
| `Assets/XRI/Settings/Resources/XRDeviceSimulatorSettings.asset` | `m_AutomaticallyInstantiateSimulatorPrefab` **debe quedar en 0**: cada escena trae su propio simulador (ver 8). |

### 5.3 Marcadores de texto en los paneles

| Panel | Marcadores |
|---|---|
| `Instruccion_3_Cierre` (campo *Qué vas a hacer*) | `{tiempo}`, `{fichas}`, `{relaciones}`, `{secretos}`, `{logro}` |
| `Correccion_*` (todos los campos) | `{origen}`, `{destino}` |

### 5.4 Portales

Cada portal activo tiene un `PortalTeleport` con:

| Campo | Para qué |
|---|---|
| `escenaDestino` | Nombre de la escena que carga. |
| `zona` | *Trigger* que, cuando la cabeza entra en él, dispara el viaje. |
| `superficie` | El *Quad* del portal; su material (URP Particles/Unlit, doble cara) recibe la vista previa. |
| `vistaPrevia` | Captura de la sala de destino (`Assets/Textures/Portales/`). Si el jugador llega por la espalda del Quad, se espeja sola. |
| `distanciaEfecto` | Desde dónde reacciona al jugador: aclara la imagen, aviva las partículas y sube el zumbido. |
| `zumbido`, `sonidoCruce` | Sonido en bucle (3D) y sonido de paso, que sobrevive a la carga de la escena. |

**Para regenerar una vista previa,** captura la sala en Play desde la entrada, con el panel y el rig ocultos, en formato vertical (768 × 1024), y reemplaza el PNG conservando su nombre.

### 5.5 Grabar el video del recorrido

El video *Recorrido Constelar* que acompaña al manual de usuario se graba en el editor, sin visor. Lo produce `RecorridoAutomatico` (`Assets/Scripts/Demo/`), que juega una partida completa como lo haría un jugador:

- Camina por rutas que siguen el suelo (incluidas las escaleras del lobby y las gradas de la sala) y gira la cabeza con suavizado. No hay cortes de cámara.
- Lee cada panel y presiona su botón. Trae cada ficha del cofre a la mano, la sostiene mientras se lee su explicación y la encaja; la primera pasa antes por un hueco equivocado.
- Conecta las relaciones siguiendo el conector con la mirada: primero el error LIBRO → AUTOR y su corrección, después las válidas. Apunta un puente para mostrar su placa.
- Recoge los cinco secretos, cierra el reto y vuelve al lobby por el portal dorado.
- Oculta las manos, los rayos y las ayudas del simulador. En la sala apaga la imagen y el sonido de los parpadeos entre fases, así que solo se ven los fundidos al cruzar un portal.

**Para grabarlo:**

1. Abre `SampleScene` y entra en Play.
2. Inicia una grabación con Unity Recorder: *Movie*, MP4, 1920 × 1080, 30 fps constantes y audio activado. Con la tasa constante, el video sale fluido aunque el editor vaya lento.
3. Llama a `TeatroCelestial.Demo.RecorridoAutomatico.Iniciar()` desde el editor. No hay un menú para hacerlo: el recorrido se lanza con código, por ejemplo desde una herramienta de automatización del editor.
4. El paso en curso se escribe en `Temp/recorrido_estado.txt`. Cuando diga `fin` (unos 7 minutos), sal de Play para cerrar el archivo.

Las rutas usan las posiciones de esta versión de las escenas (entrada, atril, globo, gradas, secretos). Si se mueven esos objetos, revisa los puntos en `RecorridoAutomatico`.

---

## 6. Cómo añadir una sala nueva

1. **Escena:** duplica `Sala_BasesDeDatos.unity` (así heredas el rig XR, el simulador con `LocomocionTecladoSimulador`, el panel, la música y el lector de instrucciones) y quita lo propio de Bases de Datos. Añádela a la *Scene List*.
2. **Scripts:** crea `Assets/Scripts/<Sala>/` con namespace `TeatroCelestial.<Sala>`. Reutiliza Core: `PanelInstruccion` y `FaseInstruccion` para las explicaciones, `GuiaEspacial` y `Resaltable` para guiar, `BloqueoAgarre` para habilitar por fases, `ScreenFader` y el patrón de parpadeo de `FlujoSala` para reubicar al jugador, `InfoAlApuntar` para explicar objetos al apuntarlos y `Secreto` para los easter eggs.
3. **Paneles:** crea los assets con *Create → Teatro Celestial → Instrucción de fase*.
4. **Portal de ida:** en el lobby, añade un `PortalTeleport` al portal libre, asigna `escenaDestino`, `superficie`, la vista previa y los sonidos, y cambia su `Rotulo` de «PRÓXIMAMENTE» al nombre de la asignatura.
5. **Portal de regreso:** copia el objeto `Portal Regreso Lobby` de la sala de Bases de Datos y colócalo a la espalda del punto de inicio.
6. **Rayos:** si la sala usa `InfoAlApuntar` o `Secreto`, añade la capa `Informativo` al `raycastMask` de los `CurveInteractionCaster` del rig.

---

## 7. Recursos y créditos

| Recurso | Origen |
|---|---|
| Modelos del teatro y de la sala | Elaborados en Blender para el proyecto. Las fuentes de la sala están en la carpeta de Google Drive de la PAE; la del lobby, en `Modelos Blender/`. |
| Imágenes de los paneles | Generadas con Gemini. |
| Vistas previas de los portales | Capturas de las propias escenas. |
| Efectos de sonido (fichas, puentes, portales, secretos) | Sintetizados para el proyecto con Python (NumPy y SciPy). Son originales. |
| Música | `01_Background_Theater.mp3`. |
| Free Outline / Linework Lite | Alexander Ameye. |
| Magic Effects Pack (partículas de los portales) | Hovl Studio. |
| Deep Space Skybox Pack | Cielo del lobby. |
| Rig XR | Unity VR Template y Starter Assets de XRI. |
| Unity Recorder | Unity Technologies. Se usa solo para grabar el video. |

---

## 8. Problemas conocidos y precauciones

- **WASD en el simulador mueve la cabeza, no el cuerpo.** La cabeza atraviesa las paredes y parece que falta colisión. `LocomocionTecladoSimulador` hace que WASD use la locomoción real; toda escena debe tenerlo en su simulador.
- **No actives la instanciación automática del simulador.** Si el simulador pasa entre escenas, conserva la cámara y los controles del lobby, y en la sala los controles quedan pegados a la cámara.
- **No edites escenas en Play Mode:** los cambios se pierden.
- **Componentes de interacción creados en tiempo de juego.** Si se añade un `XRSimpleInteractable` con `AddComponent` y se le suscribe un listener en `Awake`, en el editor el listener puede perderse. Por eso `InfoAlApuntar` y `Secreto` *heredan* de `XRSimpleInteractable` y sobrescriben `OnHoverEntered` y `OnSelectEntered`, en vez de escuchar sus eventos.
- **Caras superpuestas en los modelos importados (z-fighting).** Si dos caras de materiales distintos quedan en el mismo plano, la superficie titila al moverse. Le pasaba al cuerpo del cofre de la Fase 1: las bandas de latón coincidían con la madera en los costados, la tapa y la base. La escena usa `Assets/Models/BasesDeDatos/UTL_Cofre_Cuerpo_SinParpadeo.asset`, una copia de la malla con las caras de latón 3 mm hacia afuera; el `MeshCollider` sigue usando la malla del FBX. Si se corrige el modelo en Blender y se reexporta, se puede volver a la malla del FBX y borrar ese asset.
- **Archivos que Unity reescribe solo:** `Assets/Settings/Project Configuration/SampleScene.scenetemplate`, `Assets/XR/Settings/OpenXRPackageSettings.asset` y, a veces, los materiales `MAT_Libro*.mat`. Son cambios del editor.
- **Rendimiento en Quest:** cada portal añade cuatro sistemas de partículas y una fuente de audio. Evita sumar luces en tiempo real a los cristales o a los portales.
- **Pendiente:** pruebas en el visor y con estudiantes. Lo táctil (agarre, rebote, vibración) se ha validado sobre todo por código y en el simulador.
