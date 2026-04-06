using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class LightMaster : MonoBehaviour
{
    [Header("Matrix Settings")]
    [SerializeField] private int ledMatrixSize = 8;
    [SerializeField] private float distanceBetweenLeds = 2f;
    [SerializeField] private GameObject ledPrefab;

    [Header("UI")]
    [SerializeField] private Slider intensitySlider;
    [SerializeField] private Slider sizeSlider;
    [SerializeField] private Slider spacingSlider;

    [Header("Math")]
    [SerializeField, Range(-10f, 100f)] private float yOffset = 0;
    [SerializeField] private int xMultiplier = 1;
    [SerializeField] private int zMultiplier = 1;
    [SerializeField] private float xPow = 1;
    [SerializeField] private float zPow = 1;
    [SerializeField] private float xSpeed = 1;
    [SerializeField] private float zSpeed = 1;
    [SerializeField] private float minOscillate = -5;
    [SerializeField] private float maxOscillate = 5;

    private List<GameObject> spawnedObjects = new List<GameObject>();
    private EmissionIntensityController[,,] controllers;

    private float currentIntensity = 1f;
    private bool isRunning = false;

    private float[,,] intensities;

    void Start()
    {
        if (intensitySlider != null)
        {
            intensitySlider.minValue = 0f;
            intensitySlider.maxValue = 1f;
            intensitySlider.value = 1f;
            //intensitySlider.onValueChanged.AddListener(SetIntensityAll);
        }

        if (sizeSlider != null)
        {
            sizeSlider.minValue = 1;
            sizeSlider.maxValue = 32;
            sizeSlider.value = ledMatrixSize;
            sizeSlider.onValueChanged.AddListener(OnSizeChanged);
        }

        if (spacingSlider != null)
        {
            spacingSlider.minValue = 0.1f;
            spacingSlider.maxValue = 5f;
            spacingSlider.value = distanceBetweenLeds;
            spacingSlider.onValueChanged.AddListener(OnSpacingChanged);
        }
        //StartMatrix();
    }
    public void StartMatrix()
    {
        if (isRunning) return;

        isRunning = true;
        intensities = new float[ledMatrixSize, ledMatrixSize, ledMatrixSize];
        RebuildMatrix();
    }
    public void StopMatrix()
    {
        isRunning = false;

        foreach (var obj in spawnedObjects)
        {
            if (obj != null)
                Destroy(obj);
        }

        spawnedObjects.Clear();
    }

    public void RestartMatrix()
    {
        StopMatrix();
        StartMatrix();
    }

    // oscilaltes between
    private float OscillateLinear(float min, float max, float speed)
    {
        float t = Mathf.PingPong(Time.time * speed, 1f);
        return Mathf.Lerp(min, max, t);
    }

    // Gets the height, y, of a coordinate x and y
    private int getMaxY(int x, int z)
    {
        float yPos = (xMultiplier * Mathf.Pow(Mathf.Sin(x + OscillateLinear(minOscillate, maxOscillate, xSpeed)), xPow)) * (zMultiplier * Mathf.Pow(Mathf.Cos(z + OscillateLinear(minOscillate, maxOscillate, zSpeed)), zPow)) + yOffset;
        return (int)Mathf.Round(yPos);
    }

    // Given an x and y coordinate, check if a height, z, should be lit
    // Determined by whether or not the z positions is under the curve
    private bool isLit(int x, int y, int z)
    {
        return (y <= getMaxY(x, z));
    }

    private void RebuildMatrix()
    {
        StopMatrix();
        isRunning = true;

        controllers = new EmissionIntensityController[ledMatrixSize, ledMatrixSize, ledMatrixSize];
        intensities = new float[ledMatrixSize, ledMatrixSize, ledMatrixSize];

        Vector3 origin = transform.position;

        for (int i = 0; i < ledMatrixSize; i++) // x
        {
            for (int j = 0; j < ledMatrixSize; j++) // y
            {
                for (int k = 0; k < ledMatrixSize; k++) // z
                {
                    Vector3 pos = origin + new Vector3(
                        i * distanceBetweenLeds,
                        j * distanceBetweenLeds,
                        k * distanceBetweenLeds
                    );

                    GameObject obj = Instantiate(ledPrefab, pos, Quaternion.identity, transform);

                    var controller = obj.GetComponent<EmissionIntensityController>();
                    controllers[i, j, k] = controller;

                    float value = isLit(i, j, k) ? currentIntensity : 0f;
                    intensities[i, j, k] = value;

                    if (controller != null)
                    {
                        controller.SetIntensity(value);
                    }
                }
            }
        }
    }

    void Update()
    {
        if (!isRunning) return;
        RecalculateIntensities();
        ApplyIntensities(); 
    }

    private void RecalculateIntensities()
    {
        for (int i = 0; i < ledMatrixSize; i++)
        {
            for (int j = 0; j < ledMatrixSize; j++)
            {
                for (int k = 0; k < ledMatrixSize; k++)
                {
                    intensities[i, j, k] = isLit(i, j, k) ? currentIntensity : 0f;
                }
            }
        }
    }

    private void ApplyIntensities()
    {
        for (int i = 0; i < ledMatrixSize; i++)
        {
            for (int j = 0; j < ledMatrixSize; j++)
            {
                for (int k = 0; k < ledMatrixSize; k++)
                {
                    if (controllers[i, j, k] != null)
                    {
                        controllers[i, j, k]?.SetIntensity(intensities[i, j, k]);
                    }
                }
            }
        }
    }

    public void SetIntensityAll(float value)
    {
        currentIntensity = Mathf.Clamp01(value);

        foreach (var controller in controllers)
        {
            controller.SetIntensity(currentIntensity);
        }
    }

    public void OnSizeChanged(float value)
    {
        ledMatrixSize = Mathf.RoundToInt(value);
        if (isRunning) RebuildMatrix();
    }

    public void OnSpacingChanged(float value)
    {
        distanceBetweenLeds = value;
        if (isRunning) RebuildMatrix();
    }
    public float GetMatrixWorldSize()
    {
        return (ledMatrixSize - 1) * distanceBetweenLeds;
    }
}