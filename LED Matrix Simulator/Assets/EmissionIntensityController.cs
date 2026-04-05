using UnityEngine;
using System.Collections.Generic;

public class EmissionIntensityController : MonoBehaviour
{
    private Renderer[] renderers;
    private Color[][] defaultEmissions;

    private float intensity = 1f;

    void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();

        defaultEmissions = new Color[renderers.Length][];

        for (int i = 0; i < renderers.Length; i++)
        {
            Material[] mats = renderers[i].materials;
            defaultEmissions[i] = new Color[mats.Length];

            for (int j = 0; j < mats.Length; j++)
            {
                if (mats[j].HasProperty("_EmissionColor"))
                {
                    defaultEmissions[i][j] = mats[j].GetColor("_EmissionColor");
                    mats[j].EnableKeyword("_EMISSION");
                }
            }
        }
    }

    public void SetIntensity(float value)
    {
        intensity = Mathf.Clamp01(value);
        ApplyIntensity();
    }

    public float GetIntensity()
    {
        return intensity;
    }

    private void ApplyIntensity()
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            Material[] mats = renderers[i].materials;

            for (int j = 0; j < mats.Length; j++)
            {
                if (mats[j].HasProperty("_EmissionColor"))
                {
                    mats[j].SetColor("_EmissionColor", defaultEmissions[i][j] * intensity);
                }
            }
        }
    }
}