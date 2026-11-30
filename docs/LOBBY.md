# TAREA 09 · Lobby 3D

Abre `SalaMultijugador.unity` con Unity 6000.5.6f1 y entra en Play Mode. Esta escena es la primera en la lista de compilación.

1. Escribe un alias y elige uno de los cinco héroes. La plataforma central muestra tu personaje. Las plazas ocupadas por otras personas deshabilitan su tarjeta.
2. Crea una sala privada por Internet o en LAN. Copia el código y compártelo con quienes participarán. Los demás pueden pegarlo en **Unirse**. Una sala de Internet requiere una copia vinculada a Unity Cloud.
3. Marca **¡LISTO!**. La tarjeta y el anillo de tu plataforma pasan a verde. Cambiar de héroe devuelve tu estado a **PREPARÁNDOSE**.
4. Con el grupo listo, el Host pulsa **¡JUGAR!**. Cinemachine y Timeline encuadran al grupo y acercan la cámara al portal antes de que NGO cargue Reino Dulce para todos. **Jugar sin conexión** entra directamente a Reino Dulce.

El Host asigna las plazas, valida las acciones y publica el estado de la sala. Cada conexión solo puede cambiar su propio héroe, alias y estado. La transición se programa con el reloj del servidor. Una desconexión durante la preparación de la cinemática vuelve a habilitar las acciones de sala. Los portales del fondo representan Reino Dulce, Reino Helado, Reino de Fuego y Nocheosfera.

El lobby utiliza uGUI 2.5.0 y TextMeshPro en un Canvas con Input System, los cinco prefabs y controladores de animación del juego, Cinemachine 3.1.8, Timeline 1.8.12, Shader Graph y Particle System. Su Volume local a la escena activa Bloom, Tonemapping ACES, Color Adjustments y Vignette. UPM resolvió Cinemachine desde el registro oficial.

[Unity UI](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/index.html) · [Cinemachine en Unity 6.5](https://docs.unity.com/en-us/engine/6000.5/manual/packages-list/packages-all/pack-safe/com-unity-cinemachine) · [Posprocesado URP](https://docs.unity.com/en-us/engine/6000.0/manual/post-processing-and-full-screen-effects/urp/add-post-processing).

## Auditoría visual del rediseño

En pre-sala el botón principal JUGAR y el botón JUGAR SIN CONEXIÓN abren Reino Dulce en modo local. En una sala, LISTO permanece disponible para cada jugador y JUGAR se habilita al Host cuando todos confirman. SALIR devuelve la interfaz de conexión.

Cada instancia coloca al jugador local en la plataforma central. El panel ESCUADRA muestra los alias, los héroes, la preparación y la corona del Host. El código de la captura se generó durante una prueba por loopback. La sesión de la captura terminó al verificar SALIR.

[Especificación](LOBBY_REDESIGN_SPEC.md) · [Pre-sala](evidence/tarea09/pre-sala-1920x1080.png) · [Sala activa](evidence/tarea09/sala-lista-1920x1080.png) · [Evidencia](evidence/tarea09/results.json).
