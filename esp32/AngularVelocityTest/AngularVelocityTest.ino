#include <Wire.h>
#include <MPU6050.h>

MPU6050 mpu;

int16_t ax, ay, az;
int16_t gx, gy, gz;

float gyroX_offset = 0;
float gyroY_offset = 0;
float gyroZ_offset = 0;

void calibrateGyro() {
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
}

void setup() {
  Serial.begin(115200);
  Wire.begin();
  mpu.initialize();

  if (!mpu.testConnection()) {
    while (1);
  }

  calibrateGyro();
}

void loop() {
  mpu.getMotion6(&ax, &ay, &az, &gx, &gy, &gz);

  float gyroX = (gx - gyroX_offset) / 131.0;
  float gyroY = (gy - gyroY_offset) / 131.0;
  float gyroZ = (gz - gyroZ_offset) / 131.0;

  float accX = ax / 16384.0;
  float accY = ay / 16384.0;
  float accZ = az / 16384.0;

  Serial.print(gyroX, 3);
  Serial.print(",");
  Serial.print(gyroY, 3);
  Serial.print(",");
  Serial.print(gyroZ, 3);
  Serial.print(",");
  Serial.print(accX, 3);
  Serial.print(",");
  Serial.print(accY, 3);
  Serial.print(",");
  Serial.println(accZ, 3);

  delay(10);
}