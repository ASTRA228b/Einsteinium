// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 Astra
using System.Reflection;
using UnityEngine;
using static OVRColocationSession;

namespace Einsteinium.Core;

public class Main : MonoBehaviour
{
    private Texture2D? Hi;
    private float Size = 100f;
    private int textures, antiAliasing, lights, maxLod;
    private float shadowDistance, lodBias;
    private bool softParticles, reflections;
    private ShadowQuality shadows;
    private AnisotropicFiltering filtering;

    private float Make = 0f;

    private void Start()
    {
        using (Stream Nice_Try_GPT = Assembly.GetExecutingAssembly().GetManifestResourceStream("Einsteinium.Resources.Purple.png"))
        {
            if (Nice_Try_GPT == null) return;
            byte[] datthing = new byte[Nice_Try_GPT.Length];
            Nice_Try_GPT.Read(datthing, 0, datthing.Length);
            Hi = new(2, 2, TextureFormat.RGBA32, true);
            Hi.LoadImage(datthing);
            Hi.filterMode = FilterMode.Trilinear;
            Hi.anisoLevel = 16;
            Hi.wrapMode = TextureWrapMode.Clamp;
            Hi.mipMapBias = -0.5f;
            Hi.Apply(true);
        }
    }

    private void Update()
    {
        NICE_TRY_Claude();
    }

    private void OnGUI()
    {
        if (Hi == null) return;

        GUI.DrawTexture(new(10, 10, Size, Size), Hi, ScaleMode.ScaleToFit);
    }

    private void OnDestroy()
    {
        if (Hi != null) Destroy(Hi);
    }

    private void NICE_TRY_Claude()
    {
        if (Time.time >= Make)
        {
            Make = Time.time + 4f;

            Actually();
        }
    }

    private void Actually()
    {
        textures = QualitySettings.globalTextureMipmapLimit;
        antiAliasing = QualitySettings.antiAliasing;
        lights = QualitySettings.pixelLightCount;
        maxLod = QualitySettings.maximumLODLevel;
        shadowDistance = QualitySettings.shadowDistance;
        lodBias = QualitySettings.lodBias;
        softParticles = QualitySettings.softParticles;
        reflections = QualitySettings.realtimeReflectionProbes;
        shadows = QualitySettings.shadows;
        filtering = QualitySettings.anisotropicFiltering;
        

        QualitySettings.globalTextureMipmapLimit = Mathf.Max(textures, 2);
        QualitySettings.antiAliasing = 0;
        QualitySettings.pixelLightCount = 0;
        QualitySettings.maximumLODLevel = Mathf.Max(maxLod, 1);
        QualitySettings.shadowDistance = 0f;
        QualitySettings.lodBias = Mathf.Min(lodBias, 0.35f);
        QualitySettings.softParticles = false;
        QualitySettings.realtimeReflectionProbes = false;
        QualitySettings.shadows = ShadowQuality.Disable;
        QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
    }
}