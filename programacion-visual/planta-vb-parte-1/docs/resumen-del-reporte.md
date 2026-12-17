# Planta VB Parte 1 — Resumen del reporte

**Materia:** Programación Visual · **Carrera:** Ingeniería Electrónica,
Instituto Tecnológico de Ciudad Madero (TecNM) · **Entrega:** demostración
en laboratorio, 16 de diciembre de 2026 (completada).

## Qué hace

Interfaz gráfica en Visual Basic .NET (Windows Forms) que monitorea y
controla una planta de laboratorio por puerto serie (USB, 9600 baudios):
temperatura, humedad, concentración de gas y velocidad de la turbina.

Desde el panel se fijan mínimos y máximos de temperatura, humedad y gas,
más la velocidad de turbina deseada. El Arduino confirma encendido y
apagado, devuelve los 7 valores de configuración y, con la planta activa,
reporta los sensores cada 5 segundos con 8 valores.

## Diseño

- La velocidad de la turbina se regula por PWM (pin digital 3). El Arduino
  calcula una velocidad por variable según el exceso sobre su máximo
  configurado y aplica la mayor entre esas tres y la pedida en la interfaz.
- El reporte de sensores se procesa de forma no bloqueante, para que el
  apagado responda de inmediato y detenga la turbina.
- Las lecturas inválidas del DHT11 se descartan conservando el último valor
  válido.
- La interfaz acepta confirmaciones de estado (1 valor), el eco de
  configuración (7 valores) y el reporte de sensores (8 valores).

## Verificación

La validación final fue la demostración funcionando contra la planta del
laboratorio el día de la entrega. Este resumen no incluye mediciones ni
capturas de pruebas previas; el procedimiento de verificación paso a paso
está en `conexiones-y-protocolo.md` y en el README del proyecto.

> Versión pública sin datos personales: el reporte formal en PDF (con
> portada institucional) se conserva fuera del repositorio.
