# TAREA 10 · Campaña de los cuatro reinos

Desde `SalaMultijugador`, usa **JUGAR SIN CONEXIÓN** o crea una sala y pulsa **JUGAR** cuando todos estén listos. La partida empieza en Reino Dulce. Acércate al objetivo o al NPC y pulsa **E**. La última línea confirma la conversación, acepta el encargo o entrega la recompensa.

## Ruta principal

1. **Reino Dulce · Una luz para la plaza.** Canela pide hablar con Mayordomo Menta y examinar la baliza. Tras recibir el informe, Canela indica que el rastro sigue en Reino Helado.
2. **Reino Helado · Huellas bajo la nieve.** Criatura de Nieve pide inspeccionar el rastro y comparar el hallazgo con Pingüino explorador. La entrega abre el encargo de Princesa Flama.
3. **Reino de Fuego · La brasa que orienta.** Habla con Princesa Flama y Flambo, examina el faro y entrega el informe. La señal lleva a Hunson en Nocheosfera.
4. **Nocheosfera · El eco de los cuatro reinos.** Habla con Hunson y con Menta, examina el eco y purifica a Marceline. Cruza a Reino Dulce para avisar a Menta y vuelve con Hunson.

## Rescates secundarios

- **Volver a casa**, con Gomita verde, rescata al Guardia Banana.
- **Una voz en la tormenta**, con Pingüino Reggaetón, rescata al pingüino corrompido.
- **De vuelta al puesto**, con el Lobo, rescata al guardia de Fuego.
- **Un sitio en el grupo**, con Flambo en Nocheosfera, recluta a Marceline.

Para rescatar a un enemigo, debilítalo y pulsa **E** para purificarlo. Una segunda interacción lo recluta. El diario reconoce rescates previos cuando se acepta el encargo. Los aliados se restauran al regresar a su reino. Completar las ocho misiones otorga doce Sellos de Luz.

## Guardado y cooperativo

El Host procesa los objetivos y guarda el progreso en `campaign/progress.json`. Los clientes reciben el diario completo al conectarse y al cambiar el progreso. La memoria de rescates viaja con el diario y se usa para restaurar a los aliados en sus escenas de origen. El formato de guardado conserva los IDs de TAREA 07 y admite los archivos existentes. Si el guardado principal resulta ilegible, se intenta cargar `progress.json.bak`.
