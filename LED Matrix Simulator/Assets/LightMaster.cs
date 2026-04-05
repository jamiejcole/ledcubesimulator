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

    private List<GameObject> spawnedObjects = new List<GameObject>();
    private List<EmissionIntensityController> controllers = new List<EmissionIntensityController>();

    private float currentIntensity = 1f;
    private bool isRunning = false;

    void Start()
    {
        if (intensitySlider != null)
        {
            intensitySlider.minValue = 0f;
            intensitySlider.maxValue = 1f;
            intensitySlider.value = 1f;
            intensitySlider.onValueChanged.AddListener(SetIntensityAll);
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
    }
    public void StartMatrix()
    {
        if (isRunning) return;

        isRunning = true;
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
        controllers.Clear();
    }

    public void RestartMatrix()
    {
        StopMatrix();
        StartMatrix();
    }

    private void RebuildMatrix()
    {
        StopMatrix();
        isRunning = true;

        Vector3 origin = transform.position;

        for (int i = 0; i < ledMatrixSize; i++)
        {
            for (int j = 0; j < ledMatrixSize; j++)
            {
                for (int k = 0; k < ledMatrixSize; k++)
                {
                    Vector3 pos = origin + new Vector3(
                        i * distanceBetweenLeds,
                        j * distanceBetweenLeds,
                        k * distanceBetweenLeds
                    );

                    GameObject obj = Instantiate(ledPrefab, pos, Quaternion.identity, transform);
                    spawnedObjects.Add(obj);

                    var controller = obj.GetComponent<EmissionIntensityController>();
                    if (controller != null)
                    {
                        controllers.Add(controller);
                        controller.SetIntensity(currentIntensity);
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
}