#include <Wire.h>
#include <MPU6050.h>

MPU6050 mpu;

unsigned long lastPrint = 0;
unsigned long lastTime = 0;

int16_t ax, ay, az;
int16_t gx, gy, gz;

float angleX = 0;
float angleY = 0;
float angleZ = 0;

float gyroX_offset = 0;
float gyroY_offset = 0;
float gyroZ_offset = 0;

float offsetX = 0;
float offsetY = 0;
float offsetZ = 0;

// filter constant
float alpha = 0.98;

void calibrateGyro() {
  Serial.println("Calibrating... keep sensor still");

  int samples = 500;
  long gx_sum = 0, gy_sum = 0, gz_sum = 0;

  for (int i = 0; i < samples; i++) {
    mpu.getRotation(&gx, &gy, &gz);
    gx_sum += gx;
    gy_sum += gy;
    gz_sum += gz;
    delay(5);
  }

  gyroX_offset = gx_sum / (float)samples;
  gyroY_offset = gy_sum / (float)samples;
  gyroZ_offset = gz_sum / (float)samples;

  Serial.println("Calibration done.");
}

void resetAngle() {
  delay(300);
  offsetX = angleX;
  offsetY = angleY;
  offsetZ = angleZ;
}

void setup() {
  Serial.begin(115200);
  Wire.begin();

  mpu.initialize();

  if (!mpu.testConnection()) {
    Serial.println("MPU6050 connection failed");
    while (1);
  }

  calibrateGyro();

  lastTime = millis();
}

void loop() {
  if (Serial.available() > 0) {
    char incByte = Serial.read();
    if (incByte == 'R') {
      Serial.println("RESET RECEIVED!");
      resetAngle();
    }
  }
  unsigned long now = millis();
  float dt = (now - lastTime) / 1000.0;
  lastTime = now;

  mpu.getMotion6(&ax, &ay, &az, &gx, &gy, &gz);

  float gyroX = (gx - gyroX_offset) / 131.0;
  float gyroY = (gy - gyroY_offset) / 131.0;
  float gyroZ = (gz - gyroZ_offset) / 131.0;

  angleX += gyroX * dt;
  angleY += gyroY * dt;
  angleZ += gyroZ * dt;

  float accX = atan2(ay, az) * 180 / PI;
  float accY = atan2(-ax, sqrt(ay * ay + az * az)) * 180 / PI;

  angleX = alpha * angleX + (1 - alpha) * accX;
  angleY = alpha * angleY + (1 - alpha) * accY;

  if (now - lastPrint >= 100) {
    lastPrint = now;

    Serial.print("X");
    Serial.print(angleX - offsetX, 2);
    Serial.print(" Y");
    Serial.print(angleY - offsetY, 2);
    Serial.print(" Z");
    Serial.println(angleZ - offsetZ, 2);
  }
}