# Auditoría del proyecto Unity

**TAREA 00 · 26 de noviembre de 2026**

## Proyecto abierto

- El Editor `6000.5.6f1`, revisión `0e0577a1a2ac`, estaba abierto y listo. Unity CLI `1.0.0-beta.13` y Pipeline `1.0.1` conectaron con el Editor local.
- `Assets/Scenes/SampleScene.unity` es la única escena encontrada y la única habilitada en Editor Build Settings. La lectura MCP confirmó que es la escena activa y contiene `Main Camera`, `Directional Light` y `Global Volume`. No tenía cambios pendientes en la sesión.
- `Assets/Settings/` contiene configuraciones URP para PC y móvil, volúmenes y ajustes de render. `Assets/InputSystem_Actions.inputactions` está referenciado en Build Settings. `Assets/TutorialInfo/` contiene los dos scripts C# del proyecto base, `Readme.cs` y `ReadmeEditor.cs`.
- Se encontraron 34 archivos bajo `Assets/`, incluidos metadatos, y 26 bajo `ProjectSettings/`. Cada archivo y carpeta bajo `Assets/` tiene su `.meta`. La inspección no encontró prefabs, FBX, archivos Blender, Animator Controllers ni ensamblados de tests en `Assets/`.
- Se verificaron errores, advertencias y estado de compilación en [TEST_RESULTS.md](TEST_RESULTS.md). Los dos errores de comandos MCP se originaron al probar nombres ambiguos. La compilación informó `compilationFailed=false`.

## Paquetes verificados

- URP `17.5.0`, Input System `1.20.0`, AI Navigation `2.0.14`, Timeline `1.8.12` y uGUI `2.5.0` están declarados y resueltos.
- Unity Test Framework `1.7.0`, Multiplayer Center `1.0.1` y Unity Pipeline `1.0.1` están declarados y resueltos. Visual Scripting `1.9.11` y las integraciones de IDE y colaboración forman parte del proyecto base.
- Cinemachine, Netcode for GameObjects, Multiplayer Services, Multiplayer Play Mode y Visual Effect Graph carecen de entradas directas en esta base. Shader Graph `17.5.0` aparece como dependencia transitiva de URP. Las propuestas por hito están en [ARCHITECTURE.md](ARCHITECTURE.md).

## Git y recuperación

La carpeta del Editor no tenía raíz Git propia. Git la asociaba al repositorio del perfil de Windows, rama `rama-mauri`, sin remoto. La comprobación de `origin/main` del repositorio indicado devolvió `25e2140ade232fe1de5549b401cbd5d4673c9934`, que contenía un README con el nombre del proyecto y un `.gitignore` de Unity. El nombre y el destino indicado por el usuario permiten preparar una línea base para revisión. El remoto carecía de un proyecto Unity previo para comparar.

Se respaldaron `Assets/`, `Packages/`, `ProjectSettings/` y los documentos preexistentes fuera del proyecto. Se creó un clon hermano `HoraAventura-Revision` y la rama `feature/tarea-00-auditoria` desde `origin/main`. La rama incluye el proyecto base con sus metadatos. La copia de `ProjectSettings.asset` omite los identificadores locales de Unity Cloud. El resto de los archivos Unity de la copia coincidieron por hash con el proyecto activo antes de añadirlos a Git. Se mantuvieron el historial remoto y los archivos del proyecto original.

El `.gitignore` remoto ya excluía las cachés de Unity. La rama añade exclusiones de configuración local y archivos de credenciales. Git LFS está disponible localmente. El tamaño del contenido Unity inicial es inferior a 1 MiB, y la rama excluye los modelos fuente externos. Reevaluar LFS al incorporar binarios de producción.

## Blender y tareas pendientes

[ASSET_INVENTORY.md](ASSET_INVENTORY.md) enumera cuatro mapas, cinco personajes principales, diez casos con variantes normal y corrompida, formas especiales y faltantes. Se catalogaron 230 rutas y se abrieron 59 candidatos en Blender. Las referencias visuales de cámara y combate mencionadas en el plan se conservan como requisitos descritos. Su cotejo visual queda pendiente cuando estén disponibles para sus respectivas tareas.

La TAREA 01 permanece pendiente de revisión. Esta auditoría no exportó ni importó modelos, ni cambió escenas o scripts de juego.
