using System.IO.Ports;
using UnityEngine;
using System.Globalization;

public class GyroSerial : MonoBehaviour
{
    [SerializeField] private GameObject cube;

    SerialPort stream = new SerialPort("COM4", 115200);
    float[] lastRot = { 0f, 0f, 0f };

    private Vector3 initialRot;

    void Start()
    {
        initialRot = cube.transform.eulerAngles;

        stream.ReadTimeout = 50; // prevent freezing
        stream.Open();
    }

    float[] parseRotation(string value)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(value))
                return lastRot;

            string cleaned = value.Replace("X", "").Replace("Y", "").Replace("Z", "").Trim();

            string[] rot = cleaned.Split(' ');

            if (rot.Length < 3)
                return lastRot;

            float x, y, z;

            bool okX = float.TryParse(rot[0], NumberStyles.Float, CultureInfo.InvariantCulture, out x);
            bool okZ = float.TryParse(rot[1], NumberStyles.Float, CultureInfo.InvariantCulture, out z);
            bool okY = float.TryParse(rot[2], NumberStyles.Float, CultureInfo.InvariantCulture, out y);

            if (!okX || !okY || !okZ)
                return lastRot;

            y = -y;

            lastRot = new float[] { x, y, z };
            return lastRot;
        }
        catch
        {
            return lastRot;
        }
    }

    public void resetGyro()
    {
        if (stream.IsOpen)
            stream.Write("R");

        cube.transform.eulerAngles = initialRot;
    }

    void Update()
    {
        if (!stream.IsOpen) return;

        try
        {
            string value = stream.ReadLine();
            float[] rotation = parseRotation(value);

            cube.transform.eulerAngles = new Vector3(rotation[0], rotation[1], rotation[2]);
        }
        catch (System.TimeoutException) {}
        catch (System.Exception e)
        {
            Debug.LogWarning("Serial error: " + e.Message);
        }
    }

    void OnDestroy()
    {
        if (stream != null && stream.IsOpen)
            stream.Close();
    }
}