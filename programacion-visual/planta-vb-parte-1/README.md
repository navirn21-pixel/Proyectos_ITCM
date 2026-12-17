# Planta VB — Parte 1

Proyecto final de Programación Visual, entregado funcionando el 16 de diciembre de 2026 contra la planta armada en el laboratorio.

Interfaz en VB.NET (WinForms) que monitorea y controla una planta por puerto serial: temperatura, humedad, concentración de gas y velocidad de turbina. El Arduino lee los sensores, aplica el criterio de velocidad de turbina y reporta los valores a la interfaz.

## Contenido

- `vb/` — Solución de Visual Studio (.NET Framework 4.7.2, WinForms): selección de puerto, encender/apagar la planta, envío de rangos mínimos/máximos y velocidad de turbina, y recepción de los valores de sensores.
- `arduino/Planta_Arduino.ino` — Sketch del Arduino que corre en la planta.

## Hardware de la planta

- DHT11 (temperatura y humedad) en pin digital 5.
- Sensor de gas MQ3 en A0.
- Turbina/motor en pin digital 3 con PWM.
- LCD 16x2 I2C en dirección 0x27.

## Protocolo serial (9600 baud, 8N1)

- VB → Arduino: `1` encender, `0` apagar, y la configuración de 7 valores: `tem_min tem_max hum_min hum_max gas_min gas_max vel_tur`.
- Arduino → VB: confirmación `1`/`0`, eco de los 7 valores recibidos y, cada 5 segundos, el reporte de sensores de 8 valores: `tem hum gas vel_tur vel_tem vel_hum vel_gas vel`.

## Criterio de velocidad de turbina

La velocidad resultante es el máximo entre la velocidad pedida desde la interfaz y las calculadas por excedente de cada variable: temperatura (diferencia 0–10 °C → PWM 0–255), humedad (0–20 % → 0–255) y gas (0–40 % → 0–255).
