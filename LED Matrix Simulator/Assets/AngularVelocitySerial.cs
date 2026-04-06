using System.IO.Ports;
using UnityEngine;
using System.Globalization;

public class AngularVelocitySerial : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;

    SerialPort stream = new SerialPort("COM4", 115200);

    [SerializeField] float torqueStrength = 0.05f;
    [SerializeField] float forceStrength = 5f;
    [SerializeField] float smoothing = 10f;
    [SerializeField] float deadzone = 0.02f;

    Vector3 smoothGyro;
    Vector3 smoothAccel;

    void Start()
    {
        stream.ReadTimeout = 50;
        stream.Open();
        rb.linearDamping = 3f;
        rb.angularDamping = 2f;
    }

    void Update()
    {
        if (!stream.IsOpen) return;

        try
        {
            string line = stream.ReadLine();
            string[] parts = line.Split(',');

            if (parts.Length < 6) return;

            float gx = float.Parse(parts[0], CultureInfo.InvariantCulture);
            float gy = float.Parse(parts[1], CultureInfo.InvariantCulture);
            float gz = float.Parse(parts[2], CultureInfo.InvariantCulture);

            float ax = float.Parse(parts[3], CultureInfo.InvariantCulture);
            float ay = float.Parse(parts[4], CultureInfo.InvariantCulture);
            float az = float.Parse(parts[5], CultureInfo.InvariantCulture);

            Vector3 gyro = new Vector3(gx, gy, gz);
            Vector3 accel = new Vector3(ax, ay, az);

            if (gyro.magnitude < deadzone) gyro = Vector3.zero;
            if (accel.magnitude < deadzone) accel = Vector3.zero;

            smoothGyro = Vector3.Lerp(smoothGyro, gyro, smoothing * Time.deltaTime);
            smoothAccel = Vector3.Lerp(smoothAccel, accel, smoothing * Time.deltaTime);

            rb.AddTorque(smoothGyro * torqueStrength, ForceMode.Acceleration);

            Vector3 gravity = smoothAccel.normalized;

            Vector3 linearAccel = smoothAccel - gravity;

            if (linearAccel.magnitude < deadzone)
                linearAccel = Vector3.zero;

            rb.AddForce(linearAccel * forceStrength, ForceMode.Acceleration);
        }
        catch (System.TimeoutException) { }
        catch (System.Exception e)
        {
            Debug.LogWarning(e.Message);
        }
    }

    void OnDestroy()
    {
        if (stream != null && stream.IsOpen)
            stream.Close();
    }
}