# Análisis y Plan de Mejoras — ANVEL NOVA (`NOVALIFE1.html`)

Análisis comparativo entre `NOVALIFE1.html` y los documentos `.md` del proyecto (`contexto.md`, `entorno.md`, `explicacion.md`, `fisica.md`, `interfas.md`, `interfaz.md`, `mecanicas.MD`, `misiones.md`, `personajes.md`, `pront.md`).

---

## Lo que ya está implementado correctamente
- Base funcional en **Phaser 3** (`pixelArt: true`, `roundPixels: true`).
- **Plaza Central** con 6 zonas, 4 estaciones dinámicas, 5 niveles progresivos, patos/mariposas/palomas, Tablón Comunitario y Árbol de los Recuerdos.
- 2 de las 3 misiones implementadas (*Un amigo en el bosque — Nube* y *El festival de la cosecha*).

---

## Qué se debe crear o mejorar para llegar a la meta

### 1. Estética, identidad y personajes (`contexto.md`, `personajes.md`, `pront.md`)
- **Estética "mundo del cielo dulce" en colores pastel:** `NOVALIFE1.html` usa una paleta oscura y otoñal (`#1a1417`, `#f2e4c3`), mientras que el diseño exige **colores pastel** (café suave, rosado, amarillo, celeste, azul) y el nombre **ANVEL NOVA**.
- **Personaje predeterminado:** Reemplazar al granjero genérico (`drawFarmer()`) por el personaje base descrito en `pront.md` (estilo *Hello Kitty* pixeleada con mirada afilada, sin moño, sin vestimenta, solo collar rojo).
- **Creador de personajes (botón superior izquierdo):** Crear el menú para elegir entre un máximo de **10 personajes estilo Sanrio** y agregarles **ropa y accesorios**.

### 2. Escenarios y misión faltante (`entorno.md`, `misiones.md`, `interfaz.md`, `explicacion.md`)
- **Casa del jugador incompleta (`sala`):** Actualmente es un cuarto vacío. Debe dividirse en **3 habitaciones conectadas por puertas distintas**:
  1. **Sala de estar:** puerta al frente, dos sillones, mesa de noche y puerta hacia la cocina.
  2. **Cocina:** cocina básica pequeña y puerta distinta hacia la habitación.
  3. **Habitación:** cama al lado derecho de la puerta (para dormir y avanzar de día).
- **Calle conectora:** Escena de calle vista desde arriba que conecte Casa ↔ Cultivos ↔ Sala Común.
- **Sala Común:** Salón blanco con vidrios sin paredes sostenido por **pilares**, donde el usuario pueda **decorar**.
- **Cultivos libres + Misión faltante (*El renacer del jardín olvidado 🌱*):** Zona de cultivos con fondo al cielo sin paredes para plantar libremente, más la misión de la anciana (10 flores silvestres, 5 semillas, limpiar malas hierbas, plantar y regar).
- **Introducción narrativa (`explicacion.md`):** Escena inicial contando la historia (ciudad grande, incidente del auto incendiado, arresto y llegada al pueblo para aprender el valor de las cosas).

### 3. Mecánicas, físicas e idioma PHARSE (`fisica.md`, `mecanicas.MD`, `interfas.md`, `interfaz.md`)
- **Idioma ficticio PHARSE:** Conversar en idioma PHARSE con `ALT` y gritar en PHARSE con `K`.
- **Acciones y físicas faltantes:** Saltar (`W`) con gesto de caída, sentarse (`CTRL`), comer (`Y`) y reparar objetos (`G`).
- **HUD de supervivencia y emociones (`interfas.md`, `interfaz.md`):** Mostrar la **hora del día**, barras de **Vida**, **Hambre** y **Agotamiento** (que baje al correr), y estado de **Emociones** (*Felicidad*, *Melancolía* por falta de interacción con NPCs y *Enojo/Frustración* al fallar acciones).
- **Economía, comercio y decoración (`mecanicas.MD`):** Tienda/comercio con monedas y sistema de decoración para casa y sala común.

### 4. Correcciones técnicas en `NOVALIFE1.html`
- **Colisiones sólidas:** Agregar cuerpos de colisión estáticos a fuentes, árboles, mesas, NPCs y paredes (actualmente el jugador atraviesa todo).
- **Rendimiento en `update()`:** `drawFarmer()` borra y recrea gráficos en cada frame (60 veces/seg); reemplazar por spritesheet pixel art o redibujar solo cuando cambie la pose.
- **Unificación de controles:** Alinear teclas entre `mecanicas.MD` y `NOVALIFE1.html` (flechas/WASD, `G` solo reparar, `ALT` conversar).

---

## Prompts para crear lo que falta (optimizados para SpriteLab)

### 1. [IMAGEN] Personaje predeterminado (estilo mascota chibi bípeda, NO gato realista)
> *Nota para SpriteLab:* Elige vista **Top-Down / 4-Direction** y sube una referencia si te deja. Evita decir solo "cat" porque genera un gato de 4 patas; describe una **mascota chibi bípeda**.

```text
16-bit pixel art top-down RPG character sprite sheet, uniform grid, transparent background. Chibi anthropomorphic white kitty mascot standing upright on two legs (Sanrio kawaii style, oversized round white head, small round white body, short stubby arms and legs, NO tail visible, NO mouth, tiny yellow oval nose, 3 black whiskers on each cheek, sharp determined slanted black eyes, NO bow on ear, NO clothes, wearing only a bright red collar with a tiny gold bell). 4-direction walk cycle (down, up, left, right, 4 frames per row), consistent chibi proportions, crisp dark pixel outline, Stardew Valley style, no text, no shadows.
```

### 2. [IMAGEN] Accesorios y ropa (generar por separado para que SpriteLab no omita objetos)
> *Nota para SpriteLab:* SpriteLab suele dibujar solo 2–3 objetos si pides muchos juntos. Genera **una categoría por vez** con estos prompts cortos:

* **2A. Sombreros y diademas:**
  ```text
  16-bit pixel art item icon grid, 4 distinct headwear icons spaced evenly on transparent background: (1) pastel pink ribbon bow, (2) tiny golden crown, (3) straw sun hat, (4) pastel flower crown. Crisp dark pixel outline, Stardew Valley icon style, no text.
  ```
* **2B. Ropa y bufandas:**
  ```text
  16-bit pixel art item icon grid, 4 distinct clothing icons spaced evenly on transparent background: (1) pastel blue denim overalls, (2) cozy pastel yellow scarf, (3) pastel pink hoodie, (4) light brown explorer vest. Crisp dark pixel outline, Stardew Valley icon style, no text.
  ```

### 3. [IMAGEN] Tilesets pastel "Mundo del Cielo Dulce" (divididos en 3 hojas para SpriteLab)
> *Nota para SpriteLab:* Si mezclas casa, sala común y cultivos en un solo prompt, SpriteLab solo dibuja la cama y muebles. Usa **3 prompts separados**:

* **3A. Tileset de Casa (Sala, Cocina y Habitación):**
  ```text
  16-bit pixel art top-down interior tileset, Stardew Valley style, soft pastel cream and light wood palette, transparent background: 2 pastel pink armchairs, small wooden nightstand, compact pastel kitchen counter with sink and stove, cozy single bed with sky-blue blanket, 2 wooden interior doors, pastel wood plank floor tiles. Crisp pixel grid, no text.
  ```
* **3B. Tileset de Sala Común del Cielo (Salón de cristal con pilares):**
  ```text
  16-bit pixel art top-down tileset, sweet sky-world pastel aesthetic (white, sky blue, soft gold, pastel pink), transparent background: white marble floor tiles, tall white decorative pillars, translucent light-blue glass railing panels, pastel floral planters, floating cloud border trim, cozy white cafe table and chairs. No walls, crisp pixel art, no text.
  ```
* **3C. Tileset de Cultivos y Jardín Olvidado:**
  ```text
  16-bit pixel art top-down farming tileset, Stardew Valley style, soft pastel sky-world colors (pastel green grass, warm light-brown soil, sky-blue cloud edges), transparent background: tilled farm soil plots, wild pastel flowers, green weeds, seed packets, wooden watering can, blooming flower stages, pastel stone path tiles. Crisp pixel grid, no text.
  ```

### 4. [CORRECCIÓN DE CÓDIGO] Estética pastel, Intro narrativa y Casa de 3 habitaciones
```text
Actualiza NOVALIFE1.html manteniendo Phaser 3 (pixelArt: true):
1) Cambia toda la paleta del juego y la interfaz CSS a estética "mundo del cielo dulce" en colores pastel (celeste, rosado, amarillo suave, azul claro y café claro) y renombra el título a ANVEL NOVA.
2) Agrega una escena inicial de introducción (IntroScene) que cuente la historia de explicacion.md antes de entrar al pueblo.
3) Reemplaza la escena vacía 'sala' por 3 habitaciones conectadas por puertas distintas: Sala de estar (2 sillones, mesa de noche, puerta a cocina), Cocina básica (puerta a habitación) y Habitación (cama a la derecha para dormir).
4) Agrega colisiones estáticas (physics.add.staticGroup) a muebles, paredes, árboles, fuentes y NPCs para que el jugador no los atraviese.
```

### 5. [CORRECCIÓN DE CÓDIGO] Calle, Sala Común decorable, Cultivos y Misión "Jardín Olvidado"
```text
En NOVALIFE1.html, manteniendo Phaser 3:
1) Agrega la escena 'calle' vista desde arriba conectando Casa <-> Cultivos <-> Sala Común.
2) Crea la escena 'sala_comun' (salón blanco con vidrios sin paredes y pilares) con modo de decoración para colocar/mover muebles usando monedas.
3) Crea la escena 'cultivos' con fondo de cielo pastel y parcelas libres para plantar semillas y regar.
4) Agrega la tercera misión completa "El renacer del jardín olvidado" (NPC anciana, 10 flores silvestres, 5 semillas, limpiar maleza, plantar y regar) en el Diario de Misiones.
```

### 6. [CORRECCIÓN DE CÓDIGO] Idioma PHARSE, Físicas, HUD de Supervivencia y Comercio
```text
En NOVALIFE1.html, manteniendo Phaser 3:
1) Implementa el idioma ficticio PHARSE al conversar con ALT (mostrando texto en PHARSE con traducción opcional) y la acción de gritar con K.
2) Agrega las físicas/acciones faltantes: saltar con W (con gesto de caída), sentarse con CTRL, comer con Y y reparar objetos con G.
3) Actualiza el HUD para mostrar: Hora del día (ciclo día/tarde/noche), Vida, Hambre, Agotamiento (se consume al correr con D) y Emociones (Felicidad, Melancolía si no hablas con NPCs, Enojo si fallas acciones).
4) Agrega el menú de Creador de Personajes en la esquina superior izquierda (hasta 10 personajes Sanrio + ropa/accesorios) y comercio básico en el mercado.
5) Optimiza drawFarmer() para no recrear Graphics en cada frame de update().
```

