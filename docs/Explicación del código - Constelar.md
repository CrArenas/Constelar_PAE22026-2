# Explicación del código · Constelar

Este documento recorre el código de `Assets/Scripts/`: qué hace cada script, cómo se relacionan y qué decisiones hay detrás de ellos. Para instalar y configurar el proyecto, consulta el *Manual técnico - Constelar*.

---

## 1. Convenciones

- **Namespaces:** `TeatroCelestial` para Core, `TeatroCelestial.BasesDeDatos` para la sala y `TeatroCelestial.Demo` para el recorrido del video. *Teatro Celestial* es el nombre interno del proyecto; la aplicación se llama Constelar.
- **Idioma:** las clases, los campos y los comentarios están en español, igual que el dominio (tablas, fichas, relaciones).
- **Configuración en el inspector:** los parámetros de cada componente son campos `[SerializeField]` con `[Tooltip]`. Los datos de un reto (columnas, tipos, relaciones válidas) se editan en la escena, no en el código.
- **Comunicación por eventos:** los objetos del reto avisan con eventos de C# (`CambioEstado`, `Rechazo`, `Fallo`, `Completado`, `Cambio`), y `FlujoSala` los escucha. Así la lógica de cada objeto no depende del flujo.
- **Interacción con XRI:** donde hace falta cambiar una regla de interacción se hereda del componente de XR Interaction Toolkit (`XRSocketInteractor`, `XRSimpleInteractable`) y se sobrescriben sus métodos (`CanSelect`, `OnSelectEntered`, `OnHoverEntered`). Así no se duplica estado.

---

## 2. Core: piezas reutilizables

### 2.1 Viaje entre escenas

| Script | Responsabilidad |
|---|---|
| `ScreenFader` | Un quad pegado a la cámara que funde la vista a un color (`FadeOut`, `FadeIn`). Es compatible con *single-pass instanced*, por eso no se usa un Canvas en overlay. |
| `CambioEscena` | Corrutina estática `Ir(escena, fundido)`: funde a negro y carga la escena de forma asíncrona. |
| `PortalTeleport` | Portal inmersivo. Ver abajo. |

**`PortalTeleport` en detalle.** Cada cuadro mide la distancia de la cabeza (`Camera.main`) a la zona del portal. Se usa la cámara y no física porque el XR Origin se mueve sin Rigidbody.

- Con la proximidad `cerca` (0 lejos, 1 en el umbral) se calcula `k = cerca²`, y `Reaccionar(cerca)` ajusta en función de `k`:
  - el **color del material** de la superficie, que mezcla el tono del portal con la imagen de la sala de destino y sube su opacidad de 0,55 a 0,95;
  - la **emisión y la velocidad** de las partículas hijas, de 0,6× a 2,2× su tasa original;
  - el **volumen y el tono** del zumbido en bucle.
- Al iniciar, si el jugador ve el Quad por su cara trasera, se invierte `mainTextureScale.x` para que la imagen no salga espejada.
- `Cruzar()` hace vibrar todos los `XRBaseInputInteractor` y reproduce el sonido de paso en un objeto `DontDestroyOnLoad` (para que no se corte al cambiar de escena), y luego llama a `CambioEscena.Ir`.
- El material se instancia (`superficie.material`) y se destruye en `OnDestroy` para no dejar materiales huérfanos.

### 2.2 Paneles de instrucciones

| Script | Responsabilidad |
|---|---|
| `FaseInstruccion` | ScriptableObject con el contenido de un panel: etiqueta, título, imagen, «Qué vas a hacer», analogía, concepto y texto del botón. |
| `PanelInstruccion` | Panel en el mundo. `Mostrar(fase, alContinuar, textoBoton)` lo llena, lo coloca frente a la cabeza y lo hace aparecer. Si hay un obstáculo delante (un `SphereCast`), se acerca y se encoge en la misma proporción para verse del mismo tamaño. Al pulsar el botón ejecuta el *callback* una sola vez. |
| `ReabrirInstrucciones` | Acción del Input System (menú del control izquierdo o tecla H) que llama a `PanelInstruccion.Reabrir()`. Ese método muestra la última explicación con el botón «Cerrar», que no avanza el flujo. |
| `Bienvenida` | Muestra el panel de bienvenida una sola vez por sesión (bandera estática). Las veces siguientes solo lo deja como «último», para que se pueda reabrir. |

### 2.3 Texto en el mundo

| Script | Responsabilidad |
|---|---|
| `Etiqueta` | Fábrica estática `Crear(...)` de textos TextMeshPro en el mundo, con tamaño automático. Con `placa: true` dibuja detrás una placa azul noche con borde dorado y franja cian (sprites *sliced* de `Resources/Placa`), ajustada al texto. El orden de dibujo (placa −2, franja −1, texto 0) evita que la placa tape el texto. |
| `MirarJugador` | Gira el objeto para que quede siempre de frente a la cabeza, también al mirarlo desde arriba o desde abajo. |
| `Rotulo` | Componente de escena que crea un rótulo con placa al iniciar (título del lobby, nombres de portales, «VOLVER AL LOBBY»). |
| `InfoAlApuntar` | Placa que aparece mientras el jugador apunta al objeto. Ver abajo. |

**`InfoAlApuntar` en detalle.** Hereda de `XRSimpleInteractable`:
- En `Awake`, *antes* de `base.Awake()`, pasa sus colisionadores a la capa `Informativo`. Esa capa la detecta el rayo, pero no choca con el jugador.
- `OnHoverEntered` crea la placa la primera vez (con `Etiqueta`) y la muestra. `OnHoverExited` la oculta cuando `isHovered` vuelve a ser falso, es decir, cuando ya no la apunta ninguna mano.
- `Configurar(texto, posición)` sirve para objetos creados en tiempo de juego, como los puentes de luz.

*¿Por qué heredar en vez de escuchar `hoverEntered`?* En el editor, un listener agregado en `Awake` a un interactuable creado con `AddComponent` en tiempo de juego se perdía. Sobrescribir los métodos virtuales no depende de listeners.

### 2.4 Guía y control de la interacción

| Script | Responsabilidad |
|---|---|
| `Resaltable` | Activa o desactiva el contorno de Free Outline metiendo los *renderers* en la capa de renderizado `Resaltado`. |
| `GuiaEspacial` | Faro: un cristal que flota y gira sobre el objetivo, con un haz vertical. `Senalar(posición)` y `Ocultar()`. |
| `BloqueoAgarre` | `IXRSelectFilter` que impide que la **mano** agarre el objeto, pero deja que un socket lo sostenga. Así, bloquear una ficha no la saca de su hueco (desactivar el `XRGrabInteractable` sí lo haría). |
| `RepuestoFuente` | Dispensador: al agarrar el original, deja una copia idéntica en su lugar. Lo usan los conectores FK. |

### 2.5 Secretos (easter eggs)

`Secreto` hereda de `XRSimpleInteractable`, por la misma razón que `InfoAlApuntar`:
- Mientras no se ha recogido, gira y flota despacio en `Update`.
- `OnSelectEntered` (apuntar y apretar el grip, o agarrarlo con la mano) lo marca como `Recogido`, reproduce el sonido, hace vibrar el control y muestra durante `duracionPlaca` segundos una placa con «SECRETO n DE total», la pista y el dato curioso. Después oculta el cristal y desactiva sus colisionadores.
- `Secreto.Total` y `Secreto.Recogidos` cuentan los secretos de la escena. El resumen final de la sala los usa.

### 2.6 Locomoción y ambiente

| Script | Responsabilidad |
|---|---|
| `ConfiguracionLocomocion`, `AplicarLocomocion` | Un asset con la velocidad, que se aplica al proveedor de movimiento de cada escena. |
| `LocomocionTecladoSimulador` | Solo en el editor y en PC: WASD alimenta el joystick de movimiento real, en vez de mover la cabeza (que atravesaría las paredes). |
| `MusicaAmbiente` | Singleton `DontDestroyOnLoad`: la música no se corta al cruzar portales. Las copias de otras escenas se destruyen. |
| `Animaciones` | `Aparecer(transform)`: el objeto crece desde escala cero. |

---

## 3. Sala de Bases de Datos

### 3.1 Fase 1: fichas, huecos y tablas

| Script | Responsabilidad |
|---|---|
| `TipoDato` | Enum `INT, VARCHAR, DATE, BOOLEAN, DECIMAL, PK`, más la extensión `Explicacion()`, que da para cada tipo qué guarda y un ejemplo de la biblioteca. |
| `FichaAtributo` | Ficha agarrable de un tipo. Nace congelada en el cofre y se libera al tomarla. Al tomarla con la mano muestra encima una placa con la explicación de su tipo, que la sigue sin girar con ella (se reposiciona en `LateUpdate`) y se oculta al soltarla o al encajarla. Si se suelta sobre un hueco de otro tipo, el hueco destella y la ficha rebota. |
| `SocketAtributo` | Hereda de `XRSocketInteractor`. `CanHover` y `CanSelect` solo aceptan fichas de su `tipoEsperado`. Crea el rótulo `columna · TIPO` y emite `Rechazo` cuando le sueltan una ficha equivocada. |
| `TablaReto` | Agrupa los huecos de una estantería. Cuando todos tienen ficha, enciende el tótem, muestra la estrella en la cúpula y emite `CambioEstado`. Crea el rótulo con el nombre de la tabla. |
| `InventarioCofre` | Cofre finito: una ficha por tipo que falta, con el contador `TIPO ×N`. Mientras haya una ficha de ese tipo fuera (en la mano o suelta), no repone otra. Las fichas sueltas vuelven a los 2 s. `Recalcular` sale si la escena se está descargando, porque XRI suelta las fichas de los huecos al descargarla. |

### 3.2 Fase 2: relaciones

| Script | Responsabilidad |
|---|---|
| `ClavijaFK` | Conector macho de una tabla (`TablaOrigen`). Mientras se lleva en la mano dibuja un cable de luz hasta su tabla. Si se suelta fuera de un conector, desaparece. |
| `ConectorPK` | Hereda de `XRSocketInteractor`. Acepta clavijas de *otras* tablas y le pasa el intento a `RetoRelaciones`. |
| `RetoRelaciones` | Las reglas. Ver abajo. |
| `PuenteLuz` | Utilidades estáticas de dibujo: el arco parabólico (`PuntoArco`), el puente válido con pata de gallo en el lado «muchos» y el puente roto que se parte y cae. |

**`RetoRelaciones` en detalle.**
- `relaciones[]` es la lista de relaciones correctas: qué tabla lleva la FK (lado «muchos»), a qué tabla apunta (lado «uno»), su línea de la constelación y una `nota` opcional.
- `Intentar(clavija, conector)`:
  - **Si la relación ya estaba hecha**, solo vibra.
  - **Si es correcta**, la marca, crea el puente válido con su texto informativo (`Describir`), enciende la línea de la constelación y, si ya no falta ninguna, emite `Completado`.
  - **Si es incorrecta**, crea el puente roto y emite `Fallo` con el tipo de error que da `Clasificar`: `MuchosAMuchos` (LIBRO↔AUTOR directo), `AlReves` (la FK salió del lado «uno») o `SinRelacion`.
- `Describir` arma el texto de la placa del puente: «RELACIÓN 1:N», `UNO (1) ── (N) MUCHOS`, qué significa y la nota (en las dos relaciones de LIBRO_AUTOR, que juntas resuelven la N:M).

**El puente informativo.** `PuenteLuz.CrearValido` recibe ese texto. `AgregarInfo` crea ocho tramos con `CapsuleCollider` a lo largo del arco y añade un `InfoAlApuntar` cuya placa queda 30 cm sobre el punto medio. Así el puente se puede apuntar en cualquier parte de su recorrido.

### 3.3 Flujo y cierre

| Script | Responsabilidad |
|---|---|
| `FlujoSala` | La máquina de estados de la sala (ver el *Manual técnico*, 2.1). También cuenta los errores, hace el parpadeo y la reubicación (`Parpadear`), rellena los marcadores de los paneles y mantiene la guía (`ActualizarGuia`). |
| `Celebracion` | Abre el telón y barre los reflectores hasta dejarlos fijos y dorados sobre el escenario. |

**El resumen final.** `FlujoSala.Cerrar` copia el panel de cierre y reemplaza los marcadores:

| Marcador | Valor |
|---|---|
| `{tiempo}` | Minutos y segundos desde el inicio de la Fase 1. |
| `{fichas}` | Veces que se rechazó una ficha (`SocketAtributo.Rechazo`). |
| `{relaciones}` | Conexiones equivocadas. |
| `{secretos}` | `Secreto.Recogidos` de `Secreto.Total`. |
| `{logro}` | «¡Logro desbloqueado: Explorador estelar!» si se encontraron todos los secretos; si no, una invitación a seguir explorando. |

---

## 4. Demo: el recorrido automático

`RecorridoAutomatico` (`Assets/Scripts/Demo/`) juega la partida completa para grabar el video del recorrido. No pertenece a ninguna escena: `Iniciar()` crea el objeto con `DontDestroyOnLoad` y sobrevive al cruce de portales. Cómo se graba está en el *Manual técnico*, 5.5.

**Un guion de corrutinas.** `Start` encadena `Lobby`, `Sala` y `Regreso`. Cada paso es una corrutina corta (`FaseTablas`, `FaseRelaciones`, `ApuntarPuente`, `BuscarSecretos`) hecha con unas pocas acciones: `Caminar`, `MirarDurante`, `LeerPanel`, `Volar`, `Conexion` y `Recoger`.

**Cuerpo y mirada separados del guion.** Las corrutinas solo fijan un objetivo de posición (`objetivo`) y un punto al que mirar (`mirada`). `LateUpdate` lleva la cámara hasta ahí: la posición con `SmoothDamp`, la altura con su propio suavizado (para las escaleras) y la dirección con `SmoothDampAngle` sobre el giro y la inclinación. Luego coloca el rig con `MatchOriginUpCameraForward` y `MoveCameraToWorldLocation`. Como esto ocurre cada cuadro, después de la lógica del juego, también anula las reubicaciones de `FlujoSala.Parpadear` antes de que se vean.

**Caminar.** `Caminar` recorre una lista de puntos a 1,3 m/s y saca la altura del suelo con un rayo hacia abajo. `Rodear` y `Arco` generan los puntos para ir alrededor del cofre o por el pasillo de la sala sin atravesar nada.

**Lo que se sostiene.** Lo que está en la mano se coloca en `LateUpdate`, después de mover la cámara, en un punto fijo respecto de la cabeza (`ManoLocal`). Por eso no tiembla al girar. La clase tiene `[DefaultExecutionOrder(-50)]` para que la placa de `FichaAtributo`, que sigue a la ficha en su propio `LateUpdate`, se actualice después. `Volar` interpola entre dos funciones de posición (del cofre a la mano, de la mano al hueco), así que el destino puede moverse durante el vuelo.

**Interacción sin manos.** Agarrar una ficha invoca su evento `selectEntered` en vez de seleccionarla por el `XRInteractionManager`. Así aparece la explicación, pero XRI no intenta mover la ficha. Encajarla sí pasa por el manager (`SelectEnter` del hueco), igual que los secretos y el hover del puente.

**Fuera de cuadro.** `Preparar` apaga los renderers del rig, los rayos (`*LineVisual`, `*CurveVisual`), los tooltips de los controles y el HUD del simulador. `OcultarFundido` desactiva el *quad* del `ScreenFader` y silencia su sonido mientras se está en la sala, y los restaura antes del portal de regreso.

---

## 5. Diagrama de dependencias

```
                  ┌───────────── Core ─────────────┐
FlujoSala ──────▶ PanelInstruccion · GuiaEspacial · Resaltable
   │              BloqueoAgarre · ScreenFader · CambioEscena · Secreto
   │
   ├──▶ TablaReto ──▶ SocketAtributo ◀── FichaAtributo ──▶ Etiqueta
   ├──▶ InventarioCofre ──▶ FichaAtributo
   ├──▶ RetoRelaciones ──▶ PuenteLuz ──▶ InfoAlApuntar ──▶ Etiqueta
   │         ▲
   │     ConectorPK ◀── ClavijaFK ──▶ RepuestoFuente
   └──▶ Celebracion

PortalTeleport ──▶ CambioEscena ──▶ ScreenFader

RecorridoAutomatico (Demo) ──▶ PanelInstruccion · ScreenFader · FichaAtributo · SocketAtributo
                               ClavijaFK · RetoRelaciones · InfoAlApuntar · Secreto
```

Las flechas indican «usa o escucha a». Core nunca depende de la sala.

---

## 6. Cómo extender

| Quiero… | Dónde |
|---|---|
| Cambiar el texto de un tipo de dato | `TipoDato.Explicacion()` |
| Añadir una relación válida | El arreglo `relaciones` de `RetoRelaciones`, en la escena, y su línea en la constelación |
| Añadir o mover un secreto | Duplica un objeto de `Secretos` en la escena y edita su `pista` y su `dato`, con las líneas cortadas a mano. El total se cuenta solo. |
| Explicar cualquier objeto al apuntarlo | Añade `InfoAlApuntar` y un colisionador. El objeto pasa solo a la capa `Informativo`. |
| Añadir un portal | Ver el *Manual técnico*, secciones 5.4 y 6 |
