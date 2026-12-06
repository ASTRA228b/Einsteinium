// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 Astra
using UnityEngine;
using BepInEx;
using Einsteinium.Core;
using Einsteinium.Stuff;

namespace Einsteinium;

[BepInPlugin(Constantss.GUID, Constantss.Name, Constantss.Version)]
public class Plugin : BaseUnityPlugin
{

    private void Awake()
    {
        GameObject Plugin = new GameObject(Constantss.ObjectName);
        Plugin.AddComponent<Main>();

        DontDestroyOnLoad(Plugin);
        SuperMegaTuffShi();
    }

    private void SuperMegaTuffShi()
    {
        Debug.Log("Einsteinium Loaded tuffly!");
    }
}