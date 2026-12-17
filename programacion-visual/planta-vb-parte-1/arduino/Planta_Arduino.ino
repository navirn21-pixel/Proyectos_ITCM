/*
  Planta VB - Lado Arduino (versión del 15 dic 2026, según el código
  nuevo del maestro Francisco Javier Trejo Torres, Teams 14 dic 2026
  11:09 p. m. y 11:15 p. m.)

  Se conservan sus nombres, sus pines y su criterio de velocidad:
    DHT11 en pin 5, motor/turbina en pin 3 (PWM), MQ3 en A0,
    LCD I2C 0x27 opcional con INCLUYE_LCD.
    Criterio: la velocidad de la turbina es la mayor entre la indicada
    por Visual Basic y las calculadas por diferencia contra los rangos:
    temperatura dif. 0–10 → PWM 0–255 (×25.5/grado),
    humedad     dif. 0–20 → PWM 0–255 (×12.75/grado),
    gas         dif. 0–40 → PWM 0–255 (×6.375/unidad).

  AJUSTES respecto al código del maestro (el suyo está guardado en
  codigo-maestro-planta-v2.ino):
    1) Al apagar SÍ se detiene la turbina: analogWrite(PINMOTOR, 0).
       En el original el PWM nunca se ponía en 0 y el motor seguía
       girando aunque la planta estuviera apagada.
    2) La rama de apagado revisa tokens[0] (el original revisaba
       tokens[1] y funcionaba de casualidad).
    3) Sin delay(5000) bloqueante: el reporte de sensores cada 5 s se
       hace con millis(), así el "0" de apagado se atiende al instante.
    4) El gas se mapea de la lectura analógica (0–1023) a 0–100 %,
       que es la escala de los rangos gas_min/gas_max de la interfaz y
       la que supone el criterio (diferencia de hasta 40). Con el valor
       crudo, vel_gas se saturaba a 255 casi siempre.
    5) vel_tur llega de VB en 0–100 y se mapea a PWM 0–255 para
       compararla con vel_tem/vel_hum/vel_gas en la misma escala.
       En el reporte se sigue enviando vel_tur tal como llegó (0–100).
    6) Si el DHT11 falla una lectura (NaN), se conserva el último valor
       válido en vez de mandar basura.
    7) Si ya se recibió configuración y se apaga y vuelve a encender,
       la planta reanuda sin necesidad de reenviar los 7 valores.

  Protocolo con VB (9600 baudios, una línea por mensaje):
    VB -> Arduino: "1" encender | "0" apagar |
                   "tmin tmax hmin hmax gmin gmax vel_tur" (7 valores)
    Arduino -> VB: "1" / "0" (confirmación de estado, eco del token) |
                   eco de los 7 valores de configuración |
                   cada 5 s, 8 valores:
                   "tem hum gas vel_tur vel_tem vel_hum vel_gas vel"
                   (vel_tem/vel_hum/vel_gas/vel en escala PWM 0–255)

  Librerías: "DHT sensor library" de Adafruit (+ "Adafruit Unified
  Sensor") y "LiquidCrystal I2C" si la planta tiene LCD
  (poner INCLUYE_LCD en true).
*/

#include <LiquidCrystal_I2C.h>
#include "DHT.h"

#define DHTPIN 5
#define DHTTYPE DHT11
#define PINMOTOR 3
#define INCLUYE_LCD true    // La planta del laboratorio tiene LCD 16x2 I2C (foto 15 dic 2026)

LiquidCrystal_I2C lcd(0x27, 16, 2);
DHT dht(DHTPIN, DHTTYPE);

const int MQPIN = A0;       // Salida analógica del MQ3

int tem_min = 0, tem_max = 0, hum_min = 0, hum_max = 0;
int gas_min = 0, gas_max = 0, vel_tur = 0;
int tem = 0, hum = 0, gas = 0;
int vel_tem = 0, vel_hum = 0, vel_gas = 0, vel = 0;
bool activo = false;
bool configurado = false;
unsigned long ultimoReporte = 0;

void setup() {
  Serial.begin(9600);
  if (INCLUYE_LCD) {
    lcd.init();
    lcd.noBacklight();
  }
  dht.begin();
  pinMode(PINMOTOR, OUTPUT);
  analogWrite(PINMOTOR, 0);
}

void loop() {
  // 1) Comandos de Visual Basic (una línea por mensaje)
  if (Serial.available() > 0) {
    String linea = Serial.readStringUntil('\n');
    linea.trim();
    if (linea.length() > 0) {
      procesarLinea(linea);
    }
  }

  // 2) Planta activa: leer sensores, calcular velocidad y reportar
  //    cada 5 segundos, sin bloquear la recepción de comandos.
  if (activo && millis() - ultimoReporte >= 5000) {
    ultimoReporte = millis();
    leerSensoresYControlar();
  }
}

void procesarLinea(String linea) {
  int tokens[7];
  int numeroToken = parsearTokens(linea, tokens, 7);

  if (numeroToken == 1) {
    if (tokens[0] == 1) {
      // Encender: confirmar a VB y reanudar si ya había configuración
      if (INCLUYE_LCD) {
        lcd.backlight();
        lcd.clear();
        lcd.print("Encendiendo");
      }
      Serial.println("1");
      if (configurado) {
        activo = true;
        ultimoReporte = millis() - 5000;  // Reportar de inmediato
      }
    } else if (tokens[0] == 0) {
      // Apagar: detener la turbina y confirmar a VB
      activo = false;
      vel = 0;
      analogWrite(PINMOTOR, 0);
      if (INCLUYE_LCD) {
        lcd.clear();
        lcd.print("Apagando");
      }
      Serial.println("0");
      if (INCLUYE_LCD) {
        lcd.clear();
        lcd.noBacklight();
      }
    }
  } else if (numeroToken == 7) {
    // Configuración: guardar rangos, activar la planta y regresar el eco
    tem_min = tokens[0]; tem_max = tokens[1];
    hum_min = tokens[2]; hum_max = tokens[3];
    gas_min = tokens[4]; gas_max = tokens[5];
    vel_tur = tokens[6];
    configurado = true;
    activo = true;
    ultimoReporte = millis() - 5000;  // Reportar de inmediato
    enviarTokens(tokens, 7);
  }
}

void leerSensoresYControlar() {
  float t = dht.readTemperature();
  float h = dht.readHumidity();
  if (!isnan(t)) tem = (int)t;
  if (!isnan(h)) hum = (int)h;
  gas = map(analogRead(MQPIN), 0, 1023, 0, 100);

  vel_tem = f_vel_tem();
  vel_hum = f_vel_hum();
  vel_gas = f_vel_gas();
  int vel_tur_pwm = map(constrain(vel_tur, 0, 100), 0, 100, 0, 255);
  vel = max(vel_tur_pwm, max(vel_tem, max(vel_hum, vel_gas)));
  analogWrite(PINMOTOR, vel);

  if (INCLUYE_LCD) {
    lcd.setCursor(0, 0);
    lcd.print("Tem: "); lcd.print(tem);
    lcd.print(" Hum: "); lcd.print(hum);
    lcd.setCursor(0, 1);
    lcd.print("Gas: "); lcd.print(gas);
    lcd.print(" Vel: "); lcd.print(vel);
    lcd.print("   ");
  }
  enviarValores();
}

// Velocidad por diferencia de temperatura contra el rango (PWM 0–255)
int f_vel_tem() {
  int dif = (tem < tem_min) ? (tem_min - tem)
          : (tem > tem_max) ? (tem - tem_max) : 0;
  return constrain(map(dif, 0, 10, 0, 255), 0, 255);
}

// Velocidad por diferencia de humedad contra el rango (PWM 0–255)
int f_vel_hum() {
  int dif = (hum < hum_min) ? (hum_min - hum)
          : (hum > hum_max) ? (hum - hum_max) : 0;
  return constrain(map(dif, 0, 20, 0, 255), 0, 255);
}

// Velocidad por diferencia de gas contra el rango (PWM 0–255)
int f_vel_gas() {
  int dif = (gas < gas_min) ? (gas_min - gas)
          : (gas > gas_max) ? (gas - gas_max) : 0;
  return constrain(map(dif, 0, 40, 0, 255), 0, 255);
}

// Divide "a b c ..." en enteros; devuelve cuántos valores encontró
int parsearTokens(String linea, int *tokens, int maximo) {
  int cantidad = 0;
  int inicio = 0;
  while (cantidad < maximo) {
    int espacio = linea.indexOf(' ', inicio);
    String parte = (espacio == -1) ? linea.substring(inicio)
                                   : linea.substring(inicio, espacio);
    parte.trim();
    if (parte.length() == 0) break;
    tokens[cantidad++] = parte.toInt();
    if (espacio == -1) break;
    inicio = espacio + 1;
  }
  return cantidad;
}

// Eco de tokens separados por espacio, en una sola línea
void enviarTokens(int *tokens, int cantidad) {
  for (int i = 0; i < cantidad; i++) {
    if (i > 0) Serial.print(" ");
    Serial.print(tokens[i]);
  }
  Serial.println();
}

// Reporte de sensores: 8 valores en una sola línea
void enviarValores() {
  Serial.print(tem);     Serial.print(" ");
  Serial.print(hum);     Serial.print(" ");
  Serial.print(gas);     Serial.print(" ");
  Serial.print(vel_tur); Serial.print(" ");
  Serial.print(vel_tem); Serial.print(" ");
  Serial.print(vel_hum); Serial.print(" ");
  Serial.print(vel_gas); Serial.print(" ");
  Serial.println(vel);
}
