GANGSTERS: ESCAPE CITY — UNITY STARTER

Este paquete contiene los scripts base para un prototipo FPS en Unity.
No incluye modelos 3D, animaciones, sonidos ni una escena terminada.

INSTALACIÓN
1. Abre Unity Hub y crea un proyecto 3D (Built-in o URP).
2. Descomprime este paquete.
3. Copia la carpeta Assets del paquete dentro de la carpeta de tu proyecto Unity.
4. En Unity, crea un objeto vacío llamado Player.
5. Añade CharacterController, PlayerFPSController y PlayerVitals al Player.
6. Añade una Camera como hija de Player. Colócala en (0, 1.6, 0).
   Arrastra esa cámara al campo Player Camera del PlayerFPSController.
7. Añade WeaponSystem y GrenadeThrower al Player. Asigna la cámara FPS
   a los campos Fps Camera de ambos componentes.
8. Añade SimpleHUD a un objeto vacío llamado HUD.
9. Crea enemigos con un modelo/cápsula, Collider, NavMeshAgent y EnemyAI.
   Asígnales el tag Enemy (opcional); asegúrate de que el suelo tenga Navigation
   Static y hornea el NavMesh desde Window > AI > Navigation (según versión).
10. Etiqueta el objeto Player con el tag Player.
11. Añade suelo, edificios y obstáculos con colliders. Pulsa Play.

CONTROLES
WASD: caminar
Mouse: mirar
Shift izquierdo: correr (consume energía)
Espacio: saltar
Clic izquierdo: disparar
R: recargar
1: M14 | 2: AWM | 3: M1887
G: lanzar granada
ESC: liberar/recapturar cursor

IMPORTANTE
- Los scripts usan el sistema clásico de entrada de Unity (Input Manager).
  Si tu proyecto usa solo el nuevo Input System, activa "Both" en
  Project Settings > Player > Active Input Handling.
- Para que los enemigos persigan al jugador, hornea un NavMesh.
- Las armas son parámetros de prototipo; puedes ajustar daño, alcance,
  cargador y velocidad de disparo en el Inspector.
- El prototipo no contiene multijugador ni assets comerciales.
