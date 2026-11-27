# Tablero de tareas

Estados válidos: `PENDING`, `IN_PROGRESS`, `BLOCKED`, `IN_REVIEW`, `CHANGES_REQUESTED`, `APPROVED` y `DONE`. `DONE` requiere pruebas documentadas y revisión aprobada. Cada registro desarrollado incluye objetivo, dependencias, archivos, implementación, pruebas, resultados, problemas y revisión.

## TAREA 00 · APPROVED

- **Objetivo.** Auditar Unity, Git, GitHub y Blender, proponer arquitectura y preparar una revisión reproducible.
- **Dependencias.** Editor del proyecto, fuentes Blender, copia de recuperación, acceso al remoto y Unity MCP.
- **Archivos.** Los ocho documentos del plan y [SKILLS_INVENTORY.md](SKILLS_INVENTORY.md). La rama de revisión añade el proyecto Unity base con sus `.meta` y amplía `.gitignore`. El único ajuste en la copia del proyecto elimina los identificadores locales de Unity Cloud.
- **Implementación.** Inspección de la escena, paquetes, scripts y consola, inventario de fuentes Blender, propuestas de arquitectura y expediente de revisión.
- **Pruebas y resultados.** [TEST_RESULTS.md](TEST_RESULTS.md). Se verificaron la lectura MCP, el arranque y la salida de Play Mode y la integridad de los archivos. El Test Framework carece de suites de juego que ejecutar.
- **Problemas.** La carpeta activa pertenecía al repositorio del perfil de Windows. La rama se preparó en un clon separado del remoto indicado. El CLI publica nombres MCP ambiguos para algunos comandos. Las formas faltantes y los puntos de exportación figuran en el inventario.
- **Revisión de Antigravity.** `APPROVED` (27 de noviembre de 2026). Informe completo, hallazgos, dictámenes sobre decisiones `D-005`/`D-006` y condiciones para TAREA 01 registrados en [REVIEW_LOG.md](REVIEW_LOG.md). Rama `feature/tarea-00-auditoria`. Autorizada la transición a **TAREA 01**.

## Tareas siguientes

La dependencia de cada tarea es la aprobación de la anterior según el orden del plan.

- **TAREA 01 · PENDING (AUTORIZADA PARA INICIAR).** Exportación Blender → Unity.
- **TAREA 02 · PENDING.** Importación de personajes y CharacterShowcase.
- **TAREA 03 · PENDING.** Integración de mapas.
- **TAREA 04 · PENDING.** Controlador de personaje.
- **TAREA 05 · PENDING.** Combate.
- **TAREA 06 · PENDING.** NPC.
- **TAREA 07 · PENDING.** Misiones.
- **TAREA 08 · PENDING.** Multijugador.
- **TAREA 09 · PENDING.** Lobby 3D.
- **TAREA 10 · PENDING.** Campaña.
- **TAREA 11 · PENDING.** Jefes.
- **TAREA 12 · PENDING.** Batalla final.
- **TAREA 13 · PENDING.** Optimización y QA.
- **TAREA 14 · PENDING.** Build Windows.
