# Constelar

*Aprende uniendo estrellas.*

> La aplicación se llama **Constelar** (antes *Teatro Celestial*). El repositorio es `Constelar_PAE22026-2`; el código conserva el nombre interno en sus namespaces (`TeatroCelestial`, `TeatroCelestial.BasesDeDatos`, `TeatroCelestial.Demo`).

Manuales en [`docs/`](docs/): **Manual de usuario**, **Manual técnico** y **Explicación del código**, en Markdown y PDF. `python docs/exportar_pdf.py` regenera los PDF, con un índice enlazado al inicio y marcadores de navegación. Al manual de usuario lo acompaña el video *Recorrido Constelar* (6 min 49 s), una partida completa vista por el jugador.

Aplicación de realidad virtual educativa para la **Práctica Académica Especial (PAE) 2026-2**, Administración de Sistemas Informáticos, Universidad Nacional de Colombia, sede Manizales.

El jugador entra a un **teatro celestial** (el lobby) con cinco portales. Cada portal lleva a una sala dedicada a una asignatura, donde se aprende un tema "con las manos", mediante retos gamificados. Hoy está construida la primera sala: **Bases de Datos I – El Archivo Estelar**.

---

## Alcance actual

| Parte | Estado |
|---|---|
| Lobby (teatro con cinco portales) | Navegable. El portal **rojo** lleva a la sala de Bases de Datos. |
| Sala de Bases de Datos I | **Jugable completa**: reto, Fase 1, Fase 2, cierre y regreso al lobby (por el botón final o por el portal dorado de la entrada). |
| Portales amarillo, morado, verde y azul | Solo decoración; sus salas aún no existen. |

### Lobby (`Assets/Scenes/SampleScene.unity`)
- Teatro a escala natural (unos 40 m de diámetro), con planetario y cúpula estrellada.
- Dentro del portal rojo se ve una imagen de la sala de destino. Al acercarse, la imagen se aclara, las chispas se avivan y crece un zumbido; al cruzarlo vibran los controles, suena el paso y la pantalla funde a negro mientras carga la sala.
- Música ambiental continua: no se corta al cambiar de escena.
- Título «CONSTELAR» sobre el planetario y el nombre de cada portal sobre su dintel (el rojo: «BASES DE DATOS I»; los demás: «PRÓXIMAMENTE»). Ambos van sobre una placa azul noche con borde dorado y franja cian, el mismo estilo de los paneles de instrucciones.
- Al abrir la aplicación aparece un panel de bienvenida (qué es, cómo moverse, cómo reabrir las instrucciones). Solo la primera vez por sesión.

### Sala de Bases de Datos I (`Assets/Scenes/Sala_BasesDeDatos.unity`)
Teatro-biblioteca circular de 24 m bajo una cúpula. El estudiante construye con las manos el **modelo relacional de un sistema de biblioteca**:
- **Tablas:** AUTOR, LIBRO, USUARIO, PRESTAMO y la tabla intermedia LIBRO_AUTOR.
- **Relaciones:**
  - USUARIO → PRESTAMO (1:N)
  - LIBRO → PRESTAMO (1:N)
  - LIBRO ↔ AUTOR (N:M), resuelta con LIBRO_AUTOR

Antes de cada fase aparece un **panel explicativo** frente al jugador. Tiene una imagen, *qué vas a hacer*, una analogía ("Imagínalo así") y el concepto formal ("En bases de datos"). La fase empieza al presionar el botón del panel.

1. **El reto.** Presenta el caso de la biblioteca.
2. **Fase 1 · Tablas y atributos.**
   - El cofre del centro guarda una ficha por cada tipo de dato que falta. Cada una tiene un contador de huecos pendientes (×N). El cofre se ve estable, sin parpadeos, desde cualquier ángulo.
   - La forma de cada ficha delata su tipo: cubo = INT, prisma = VARCHAR, disco = DATE, moneda = BOOLEAN, cilindro = DECIMAL y llave dorada = PRIMARY KEY.
   - Al agarrar una ficha, encima aparece una placa que explica su tipo de dato, con un ejemplo de la biblioteca (p. ej. *VARCHAR: texto de largo variable, `titulo = 'Cien años de soledad'`*).
   - Cada estantería muestra arriba el nombre de su tabla, y cada hueco el nombre de su columna y su tipo (p. ej. `titulo · VARCHAR`). Los dos van en placas que giran para quedar siempre de frente al jugador, desde cualquier ángulo. En el cofre, cada ficha muestra su tipo y cuántas faltan.
   - Los libros de las estanterías y los decorativos son de cuero de colores (vino, ocre, verde y azul) con páginas color crema.
   - Cada hueco de una tabla solo acepta su tipo. Si la ficha no corresponde, rebota con un destello rojo, sonido y vibración del control.
   - Al completar una tabla, se enciende su tótem y aparece su estrella en la cúpula.
3. **Fase 2 · Relaciones.**
   - Se lleva el conector **FK** de una tabla al conector **PK** de otra.
   - Si la relación es correcta, aparece un **puente de luz cian** con pata de gallo en el lado "muchos" y se enciende su línea en la constelación.
   - Al **apuntar un puente con el rayo** aparece una placa con su tipo de relación (1:N), qué tabla es el lado «uno» y cuál el «muchos», y qué significa. Las dos de LIBRO_AUTOR recuerdan que juntas resuelven la N:M.
   - Si es incorrecta, el puente sale rojo, se parte y cae. Luego la pantalla parpadea, el jugador reaparece en el centro de la sala mirando a las tablas y una ventana explica la corrección según el error: relación N:M directa (debe pasar por LIBRO_AUTOR), FK del lado equivocado, o tablas que no se relacionan.
4. **Fase 3 · Cierre.**
   - La constelación de la cúpula (el diagrama E-R) queda completa.
   - El telón se abre y los reflectores iluminan el escenario.
   - Aparece un **resumen de desempeño**: tiempo, fichas mal encajadas, relaciones mal conectadas y secretos encontrados (con el logro *Explorador estelar* si se hallan todos).
   - Un botón lleva de vuelta al lobby.

**Secretos (easter eggs):** cinco cristales cian escondidos por la sala (gradas, libros sueltos, detrás de las mesas). Se recogen apuntándolos y apretando el grip; cada uno muestra una pista útil para el reto y un dato curioso sobre la historia de las bases de datos.

**Salida en cualquier momento:** a la espalda del punto de inicio hay un portal dorado, «VOLVER AL LOBBY», con la vista del teatro dentro.

**Guía para el jugador:**
- Lo que hay que agarrar o donde hay que soltarlo se resalta con un **contorno cian sutil** (Free Outline). Se ve tenue incluso detrás de otros objetos.
- Un **faro dorado** marca hacia dónde ir.
- Entre fases, la pantalla **parpadea** y el jugador reaparece en la entrada, mirando al escenario, con el panel de la siguiente fase.

**Confort en VR:**
- Locomoción suave a **1,8 m/s**, un valor único para todo el juego.
- Fundidos a negro en cada traslado, sin viñeta de túnel.
- Rampas de colisión en las escaleras.

---

## Requisitos

- **Unity 6000.3.21f1** con Universal Render Pipeline 17.3.
- XR Interaction Toolkit 3.5.1, OpenXR 1.17 (perfiles Meta Quest y Android XR) y XR Hands 1.8.
- Unity Recorder 5.1.8, solo en el editor, para grabar el video del recorrido.
- Visor compatible con OpenXR (probado como objetivo: Meta Quest), o el **XR Interaction Simulator** para probar en PC.

## Cómo ejecutar

1. Abre el proyecto en Unity 6000.3.21f1.
2. Abre `Assets/Scenes/SampleScene.unity` (el lobby) y presiona **Play**.
3. Camina hasta el portal rojo para entrar a la sala. También puedes abrir `Sala_BasesDeDatos.unity` directamente.

Las dos escenas están en *Build Settings*, con el lobby primero.

### Controles en el simulador (PC)

| Acción | Tecla |
|---|---|
| Caminar (locomoción real, con colisión) | **W A S D** |
| Mirar | Mouse |
| Subir o bajar la cabeza | Q / E |
| Agarrar | Grip del control simulado (ver la ayuda del simulador) |
| Presionar botones de los paneles | Apuntar con el rayo y usar el gatillo |
| Volver a ver las instrucciones | **H** (en el visor: botón de menú del control izquierdo) |

En el visor, la locomoción es con el joystick izquierdo, y para agarrar se usa el grip o la mano.

---

## Estructura del proyecto

```
Assets/
├─ Scenes/                 SampleScene (lobby) · Sala_BasesDeDatos
├─ Scripts/
│  ├─ Core/                Piezas reutilizables entre salas
│  ├─ Lobby/               Instrucciones/ (bienvenida del lobby)
│  ├─ SalaBasesDeDatos/    Mecánicas de la sala + Instrucciones/ (paneles)
│  └─ Demo/                Recorrido automático para grabar el video
├─ Models/                 Teatro (lobby) · BasesDeDatos (sala y kits)
├─ Prefabs/                Portales · UI/PanelInstruccion
├─ Audio/                  BasesDeDatos (efectos) · Portales · Musica
├─ Textures/              Instrucciones (imágenes de los paneles) · Libros (cuero y papel) · Portales (vistas previas)
├─ Resources/Placa/       Sprites de las placas de los rótulos
├─ Materials/BasesDeDatos  Puentes de luz, faro y libros
├─ Shaders/                ScreenFade (parpadeo VR) · Resalte (faro)
└─ Settings/               ConfiguracionLocomocion · ResaltadoOutline · presets URP
docs/                      Manuales (Markdown + PDF) y exportar_pdf.py
Modelos Blender/           Fuentes .blend del lobby
Packages/dev.ameye.linework-lite/   Free Outline (embebido)
```

### Scripts principales

**`Core/`** (reutilizables para las próximas salas)

| Script | Qué hace |
|---|---|
| `ScreenFader` | Fundido a negro pegado a la cámara (compatible con single-pass instanced). |
| `PortalTeleport`, `CambioEscena` | Viaje entre escenas con fundido; el portal muestra la sala de destino y reacciona al acercarse (partículas, zumbido, vibración y sonido al cruzar). |
| `InfoAlApuntar` | Placa informativa al apuntar un objeto con el rayo (la usan los puentes de luz). Sus colisionadores van en la capa `Informativo`, que no choca con nada. |
| `Secreto` | Easter egg: cristal escondido que al recogerlo muestra una pista y un dato curioso; el resumen cuenta cuántos se encontraron. |
| `PanelInstruccion`, `FaseInstruccion` | Panel de explicación por fase (contenido en ScriptableObjects). |
| `ReabrirInstrucciones`, `Bienvenida` | Vuelve a mostrar la última explicación con el botón de menú (o H); muestra la bienvenida al abrir la app. |
| `Rotulo` | Texto fijo de la escena sobre una placa (nombres de portales, título). |
| `Resaltable` | Activa el contorno de Free Outline mediante la capa de renderizado `Resaltado`. |
| `GuiaEspacial` | Faro que señala a dónde ir. |
| `BloqueoAgarre` | Permite o bloquea que la mano agarre algo, sin sacarlo de un socket. |
| `RepuestoFuente` | Dispensador: al tomar un objeto deja una copia en su lugar (lo usan los conectores FK). |
| `ConfiguracionLocomocion`, `AplicarLocomocion` | Velocidad de movimiento única para todo el juego. |
| `LocomocionTecladoSimulador` | En el simulador, WASD maneja la locomoción real en vez de la cabeza. Solo PC. |
| `MusicaAmbiente` | Música continua entre escenas. |
| `Etiqueta`, `MirarJugador`, `Animaciones` | Utilidades de presentación (rótulos de texto en el mundo, con placa opcional; orientación de frente al jugador; apariciones). |

**`SalaBasesDeDatos/`**

| Script | Qué hace |
|---|---|
| `FlujoSala` | Orquesta reto → Fase 1 → Fase 2 → cierre, la guía y las métricas. |
| `InventarioCofre` | Cofre finito con contadores por tipo de dato. |
| `FichaAtributo`, `SocketAtributo`, `TipoDato` | Fichas tipadas (con su explicación al agarrarlas) y huecos que solo aceptan su tipo. |
| `TablaReto` | Detecta tablas completas (tótem y estrella). |
| `ClavijaFK`, `ConectorPK`, `RetoRelaciones`, `PuenteLuz` | Reglas y visuales de las relaciones. |
| `Celebracion` | Telón y reflectores del cierre. |

**`Demo/`**

| Script | Qué hace |
|---|---|
| `RecorridoAutomatico` | Juega la partida completa como un jugador (caminar, agarrar fichas, conectar relaciones, recoger los secretos, volver al lobby) para grabar el video con Unity Recorder. No está en ninguna escena: se lanza con `TeatroCelestial.Demo.RecorridoAutomatico.Iniciar()` en Play. Detalles en el *Manual técnico*, 5.5. |

### Cómo editar el contenido sin código
- **Textos e imágenes de los paneles:** `Assets/Scripts/SalaBasesDeDatos/Instrucciones/*.asset`. Las ventanas de corrección (`Correccion_*.asset`) admiten `{origen}` y `{destino}`.
- **Nombres de columnas:** campo *Nombre Columna* de cada hueco (`SocketAtributo`) en la escena.
- **Velocidad del jugador:** `Assets/Settings/ConfiguracionLocomocion.asset`.
- **Grosor y color del resaltado:** `Assets/Settings/ResaltadoOutline.asset`.
- **Sonidos:** reemplaza el `.wav` en `Assets/Audio/BasesDeDatos/` o `Assets/Audio/Portales/` conservando el nombre.
- **Explicación de cada tipo de dato:** `TipoDato.Explicacion()` en `TipoDato.cs`.
- **Secretos:** objetos hijos de `Secretos` en la escena de la sala; campos *Pista* y *Dato* (las líneas se cortan a mano).
- **Vistas previas de los portales:** `Assets/Textures/Portales/`.
- **Punto de reaparición entre fases:** objeto `PuntoInicio` en la escena de la sala. Tras un error de relación: objeto `PuntoCentro`.

---

## Créditos y recursos

- **Modelos 3D** del teatro y de la sala: elaborados en Blender para el proyecto. La sala se exportó desde `Sala_BasesDeDatos.blend`.
- **Imágenes de los paneles:** generadas con Gemini.
- **Efectos de sonido:** sintetizados para el proyecto (originales).
- **Música:** `01_Background_Theater.mp3`, de la carpeta del proyecto PAE.
- **Free Outline / Linework Lite**, de Alexander Ameye.
- **Magic Effects Pack**, de Hovl Studio (portales).
- **Deep Space Skybox Pack** (cielo).
- **Unity VR Template** y XR Interaction Toolkit Starter Assets (rig XR).

## Próximos pasos

- Salas de los portales amarillo, morado, verde y azul.
- Pruebas con estudiantes en visor y ajuste de la dificultad y los textos.
