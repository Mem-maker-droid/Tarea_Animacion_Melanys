# Tarea de Animación — Bounce_Distance

**Versión de Unity:** 2020.3.19f1 (la que pide el proyecto original).

## Cómo abrirlo
1. Abre **Unity Hub** → **Add** → selecciona esta carpeta.
2. Abre el proyecto con la versión **2020.3.19f1**.
3. En `Assets/CreativeCore_Animation/Scenes`, abre **TutorialScene_Animation_Outdoor**.
4. Selecciona el objeto **Ball** y dale **Play**.

## Qué se hizo
- Se creó el clip `Assets/CreativeCore_Animation/Animations/Bounce_Distance.anim`.
- Se creó el controlador `Bounce_Distance.controller` con un estado único que reproduce ese clip.
- El clip anima la posición X, Y, Z y la escala Y de la pelota:
  - La pelota avanza ~9 unidades sobre el suelo (movimiento en X).
  - Toca el suelo 4 veces (en 0.6 s, 1.6 s, 2.6 s y 3.6 s), cumpliendo con el mínimo de 3 rebotes.
  - Cada salto es más bajo (2.2 → 1.45 → 0.95), lo que simula pérdida de energía.
  - En el contacto la pelota se aplasta un poco (escala Y de 0.8 a 1.2) para dar sensación de rebote.
- El clip está en **Loop**, así que se repite mientras la escena esté en Play.

## Archivo generador
`Assets/Editor/CreateBounceDistance.cs` es el script que construyó el clip y el controlador. No es necesario ejecutarlo otra vez, pero está incluido como documentación.
