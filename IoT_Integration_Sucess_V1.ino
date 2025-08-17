#include <ESP8266WiFi.h>
#include <ESP8266HTTPClient.h>

#define SENSOR_PIN D0
#define BUZZER_PIN D3

// Replace these with your WiFi credentials
const char* ssid = "realme C25s";
const char* password = "0987654321";

// Your ASP.NET Core API endpoint
const String serverUrl = "http://192.168.206.232:4020/FireDetection/fireBreakoutAlert";

void setup() {
  pinMode(SENSOR_PIN, INPUT);
  pinMode(BUZZER_PIN, OUTPUT);
  Serial.begin(9600);
  Serial.println("Connecting to WiFi...");

  WiFi.begin(ssid, password);
  while (WiFi.status() != WL_CONNECTED) {
    delay(500);
    Serial.print(".");
  }

  Serial.println("\nConnected to WiFi");
  Serial.println("🔥 Fire Detection System Initialized...");
}

void loop() {
  int sensorState = digitalRead(SENSOR_PIN);

  if (sensorState == LOW) {  // Fire or smoke detected
    Serial.println("🚨 Fire/Smoke Detected! Sending Alert...");
    tone(BUZZER_PIN, 1000);  // 1kHz tone

    sendFireAlert();  // Send alert to API
    delay(5000);      // Wait to avoid multiple alerts
  } else {
    noTone(BUZZER_PIN);
  }

  delay(300);
}

void sendFireAlert() {
  if (WiFi.status() == WL_CONNECTED) {
    WiFiClient client;
    HTTPClient http;

    http.begin(client, serverUrl);  // <-- Updated for new API
    http.addHeader("Content-Type", "application/json");

    // Replace with your actual JSON body matching FireBreakOut class
    String payload = "{\"breakoutPlace\": \"Room A\", \"AlertType\": \"Fire Detected\"}";

    int httpResponseCode = http.POST(payload);
    Serial.print("HTTP Response Code: ");
    Serial.println(httpResponseCode);

    http.end();
  } else {
    Serial.println("❌ WiFi Disconnected. Cannot send alert.");
  }
}
