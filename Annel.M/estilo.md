# Guía de Estilo y Paleta — ANVEL NOVA ("Mundo del Cielo Dulce")

Documento de referencia artística para mantener coherencia visual en sprites, escenarios, UI y futuras expansiones del proyecto.

---

## 1. Dirección de Arte
- **Estilo base:** Pixel Art 16-bit acogedor (*Cozy Top-Down / 3/4 RPG*), inspirado en *Stardew Valley* y el universo *Sanrio*, con estética de **mundo flotante en el cielo dulce**.
- **Reglas de renderizado:**
  - `pixelArt: true` y `roundPixels: true` en Phaser 3 (`image-rendering: pixelated` en CSS).
  - **Outlines selectivos (Selout):** Contornos en café cacao oscuro (`#5c3d2e`) o azul pizarra suave (`#4a6b82`) en lugar de negro puro (`#000000`), para que todo se sienta cálido y suave.
  - **Hue Shifting (desplazamiento de tono):** Las sombras viran hacia tonos fríos/lavanda-café y las luces hacia crema/amarillo cálido.
  - **Textura de suelos y profundidad:** Suelos con patrón de tablones, baldosas, césped con briznas y flores pequeñas, sombras suaves debajo de cada mueble/árbol/personaje (`rgba(125, 90, 68, 0.28)`), y partículas ambientales (nubes flotantes, pétalos, destellos).

---

## 2. Paleta de Colores Oficial ("Cielo Dulce Pastel")

| Rol | Nombre | Hex | Uso principal |
| :--- | :--- | :--- | :--- |
| **Cielo / Fondo** | Celeste Nube | `#bde7fb` | Cielo exterior, bordes de islas flotantes, agua |
| **Cielo Profundo** | Azul Dulce | `#8ec5fc` | Vidrios, botones activos, detalles mágicos |
| **Acento Principal** | Rosa Algodón | `#f9c6d7` | Sillones, flores, botones, marcos festivos |
| **Acento Rosa Oscuro** | Rosa Fresa | `#e07a9b` | Sombras de flores, subtítulos, corazones |
| **Luz / Calidez** | Amarillo Vainilla | `#fef0b3` | Faroles, sol, etiquetas, monedas |
| **Madera Clara** | Café Caramelo | `#c8a27a` | Paredes, pisos de madera, mesas, tierra |
| **Madera / Contorno** | Café Cacao | `#7d5a44` / `#5c3d2e` | Contornos, marcos, texto principal |
| **Crema / Nubes** | Crema Nube | `#fff9ec` | Paneles UI, nubes, mármol de la Sala Común |
| **Pasto / Jardín** | Menta Pastel | `#c9f2c7` / `#9be3a8` | Praderas, hojas, arbustos del bosque |
| **Lavanda** | Lila Sueño | `#d5c6f7` | Habitación, flores silvestres, detalles nocturnos |

---

## 3. Escala y Proporciones
- **Personaje principal:** Base `36×40 px` escalado a `1.35×` (`~49×54 px` en pantalla).
- **Muebles y props:** Escala `1.25×` a `1.5×`, siempre con sombra elíptica en la base y hitbox en la mitad inferior para simular profundidad 2.5D (el jugador puede pasar por detrás del respaldo/techo y choca con la base).
- **Tiles de suelo:** Módulos de `32×32 px` con variación sutil para evitar repetición plana.

