# Manual de usuario · Constelar

*Aprende uniendo estrellas.*

Constelar es una aplicación de realidad virtual para aprender asignaturas de Administración de Sistemas Informáticos (Universidad Nacional de Colombia, sede Manizales) resolviendo retos con las manos. Este manual explica cómo usarla, tanto en el visor como en el computador.

Acompaña a este manual el video *Recorrido Constelar* (6 min 49 s), que muestra una partida completa vista por el jugador: del lobby a la Sala de Bases de Datos I, las tres fases del reto, los cinco secretos y el regreso al lobby.

---

## 1. Qué necesitas

| Opción | Qué hace falta |
|---|---|
| **Visor** (recomendado) | Un visor compatible con OpenXR, como Meta Quest, con la aplicación instalada. Despeja un espacio de unos 2 × 2 m. |
| **Computador** | El proyecto abierto en Unity 6000.3.21f1. Se juega con teclado y mouse mediante el simulador de XR. |

## 2. Controles

### En el visor

| Acción | Cómo |
|---|---|
| Caminar | Joystick izquierdo |
| Girar | Joystick derecho |
| Agarrar una ficha o un conector | Acerca la mano y aprieta el **grip** (botón lateral). También funciona con las manos, sin controles. |
| Presionar un botón de un panel | Apunta con el rayo y aprieta el **gatillo**, o tócalo con el dedo. |
| Ver qué relación es un puente | Apunta al puente con el rayo. |
| Recoger un cristal secreto | Apúntalo con el rayo y aprieta el **grip**. |
| Volver a ver las instrucciones | Botón de **menú** del control izquierdo. |

### En el computador (simulador)

| Acción | Tecla |
|---|---|
| Caminar | **W A S D** |
| Mirar | Mouse |
| Subir o bajar la cabeza | Q / E |
| Agarrar | Grip del control simulado (la ayuda del simulador, en pantalla, muestra la tecla) |
| Presionar botones | Apuntar con el rayo y usar el gatillo |
| Volver a ver las instrucciones | **H** |

---

## 3. El lobby

![El lobby: el planetario, el título y los portales](img/lobby.png)

Al abrir la aplicación apareces en un teatro bajo las estrellas, con un planetario en el centro. La primera vez se abre un panel de bienvenida que explica qué es Constelar y cómo moverte. Ciérralo con su botón.

En el escenario hay **cinco portales**:

- El **portal rojo** («BASES DE DATOS I») lleva a la sala de Bases de Datos.
- Los demás dicen «PRÓXIMAMENTE»: sus salas todavía no existen.

![El portal rojo: dentro se ve la sala de destino](img/portal_rojo.png)

Dentro de cada portal se ve una imagen de la sala a la que lleva. Al acercarte, la imagen se aclara, las chispas se avivan y crece un zumbido. Para entrar, **camina a través del portal**: los controles vibran, suena el paso y la pantalla funde a negro mientras carga la sala.

---

## 4. Sala de Bases de Datos I: «El Archivo Estelar»

![La sala vista desde la entrada](img/sala.png)

En esta sala construyes con las manos el **modelo relacional de una biblioteca**, con cinco tablas: AUTOR, LIBRO, USUARIO, PRESTAMO y LIBRO_AUTOR.

Antes de cada fase aparece un panel con cuatro partes: una imagen, *qué vas a hacer*, una analogía («Imagínalo así») y el concepto formal («En bases de datos»). La fase empieza cuando presionas el botón del panel. Si quieres releerlo después, usa el botón de menú (o la tecla H).

**Te guían dos cosas:**
- Un **contorno cian** marca lo que puedes agarrar o el lugar donde soltarlo.
- Un **faro dorado** flota sobre el sitio al que debes ir.

### 4.1 El reto
El primer panel presenta el caso: la biblioteca necesita organizar sus libros, autores, usuarios y préstamos.

### 4.2 Fase 1 · Tablas y atributos
1. Ve al **cofre** del centro. Tiene una ficha por cada tipo de dato que falta, con un contador (×N) de cuántas quedan.
2. **Agarra una ficha.** Encima aparece una placa que explica su tipo de dato, con un ejemplo de la biblioteca:

   | Ficha | Tipo | Qué guarda |
   |---|---|---|
   | Cubo | INT | Números enteros |
   | Prisma | VARCHAR | Texto de largo variable |
   | Disco | DATE | Fechas |
   | Moneda | BOOLEAN | Verdadero o falso |
   | Cilindro | DECIMAL | Números con decimales exactos (dinero) |
   | Llave dorada | PRIMARY KEY | El identificador único de cada fila |

3. Llévala a una estantería. Sobre cada hueco están el nombre de la columna y su tipo (por ejemplo `titulo · VARCHAR`). **Cada hueco solo acepta su tipo**: si la ficha no corresponde, rebota con un destello rojo y el control vibra.
4. Al llenar todos los huecos de una tabla, se enciende su tótem y aparece su estrella en la cúpula.
5. Si sueltas una ficha en el aire, vuelve sola al cofre a los dos segundos.

Cuando completas las cinco tablas, la pantalla parpadea y reapareces en la entrada con el panel de la Fase 2.

### 4.3 Fase 2 · Relaciones
1. Agarra el conector **FK** (macho) de una tabla. Mientras lo llevas, un cable de luz lo une a su tabla.
2. Llévalo al conector **PK** (hembra) de otra tabla.
3. **Si la relación es correcta**, aparece un puente de luz cian con una pata de gallo en el lado «muchos», y su línea se enciende en la constelación de la cúpula.
4. **Apunta a un puente con el rayo** para ver qué relación es: su cardinalidad (1:N), qué tabla es el lado «uno» y cuál el «muchos», y qué significa.
5. **Si la relación es incorrecta**, el puente sale rojo, se parte y cae. La pantalla parpadea, reapareces en el centro de la sala y una ventana te explica el error:
   - Conectaste directo dos tablas de una relación muchos a muchos (LIBRO y AUTOR): debe pasar por LIBRO_AUTOR.
   - La llave foránea salió del lado equivocado.
   - Las dos tablas no se relacionan en este modelo.

Las relaciones correctas son: USUARIO → PRESTAMO, LIBRO → PRESTAMO, y LIBRO ↔ AUTOR a través de LIBRO_AUTOR.

### 4.4 Fase 3 · Cierre

![El resumen final](img/cierre.png)

Con todas las relaciones hechas, el telón se abre, los reflectores iluminan el escenario y la constelación de la cúpula (el diagrama entidad-relación) queda completa. El panel final muestra tu **desempeño**:

- Tiempo que tardaste.
- Fichas soltadas en el hueco equivocado.
- Relaciones mal conectadas.
- Secretos encontrados y, si los hallaste todos, el logro **Explorador estelar**.

El botón del panel te lleva de vuelta al lobby.

### 4.5 Secretos escondidos
En la sala hay **cinco cristales cian** escondidos que giran y flotan despacio: en las gradas, junto a los libros sueltos y detrás de las mesas. Apúntalos y aprieta el grip para recogerlos. Cada uno muestra durante unos segundos:

- **Una pista** que ayuda en el reto.
- **Un dato curioso** sobre la historia de las bases de datos.

No son obligatorios, pero cuentan en el resumen final.

### 4.6 Salir de la sala cuando quieras

![El portal de regreso, a la espalda de la entrada](img/portal_regreso.png)

A la espalda del punto de inicio hay un **portal dorado** con el rótulo «VOLVER AL LOBBY». Funciona como los del lobby: dentro se ve el teatro, y al cruzarlo vuelves. Si sales antes de terminar, el progreso de la sala se pierde.

---

## 5. Consejos y problemas frecuentes

| Situación | Qué hacer |
|---|---|
| No sé qué hacer ahora | Busca el faro dorado y los objetos con contorno cian, o presiona el botón de menú (H) para releer el panel. |
| No puedo agarrar las fichas | Las fichas se pueden agarrar solo desde que empieza la Fase 1, después de presionar el botón del panel. |
| La ficha rebota | Ese hueco es de otro tipo: mira el tipo escrito sobre el hueco. |
| El panel quedó muy cerca | Si hay un mueble delante, el panel se acerca y se encoge para no quedar enterrado. Da un paso atrás si te resulta incómodo. |
| Me mareo | Muévete despacio y haz pausas. Los traslados entre fases usan fundido a negro para reducir el mareo. |
