# Planta VB Parte 1 — Conexiones y protocolo

Proyecto de Programación Visual (Ingeniería Electrónica, Instituto Tecnológico
de Ciudad Madero). Demostrado funcionando en el laboratorio el 16 de
diciembre de 2026.

## Hardware de la planta (ya armada en el laboratorio)

| Señal | Pin en Arduino | Notas |
|---|---|---|
| Sensor de gas MQ3 (salida analógica) | A0 | Lectura 0–1023, convertida a 0–100 % en el sketch |
| Turbina / motor | Digital 3 (PWM) | Velocidad regulada con `analogWrite` |
| DHT11 (temperatura y humedad) | Digital 5 | Línea DATA |
| LCD 16x2 I2C | SDA / SCL, dirección 0x27 | Se enciende/apaga con la planta |
| Comunicación con la laptop | USB, 9600 baudios, 8N1 | Puerto serie |

## Protocolo serie (mensajes de texto, una línea por mensaje)

- **Encendido / apagado:** la interfaz envía `1` o `0`; el Arduino confirma
  con el mismo valor. Al apagar, la turbina se detiene (PWM en 0) y el LCD
  se apaga.
- **Configuración (7 valores):** `tem_min tem_max hum_min hum_max gas_min
  gas_max vel_tur`. El Arduino devuelve el eco de los 7 valores recibidos.
  Rangos de la interfaz: temperatura 0–50; humedad, gas y turbina 0–100.
- **Reporte de sensores (8 valores, cada 5 s):** `tem hum gas vel_tur
  vel_tem vel_hum vel_gas vel`, donde `vel` es la velocidad resultante de
  la turbina en PWM (0–255); la interfaz la muestra en porcentaje.

## Criterio de velocidad de la turbina

El Arduino calcula una velocidad por cada variable según qué tan fuera de
su rango configurado esté la lectura, y aplica la mayor entre esas tres y
la velocidad pedida desde la interfaz:

- Temperatura: diferencia de 0–10 °C sobre el máximo → PWM 0–255.
- Humedad: diferencia de 0–20 % sobre el máximo → PWM 0–255.
- Gas: diferencia de 0–40 % sobre el máximo → PWM 0–255.

## Archivos del proyecto

- `Planta_Arduino.ino` — sketch del Arduino.
- Solución de Visual Basic .NET (Windows Forms) — interfaz de monitoreo y
  control, con los seis eventos de la especificación: carga del formulario,
  selección de puerto, conexión, encendido/apagado, recepción de datos y
  envío de la configuración.
