using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class WavePanel : MonoClassBase
{
    [SerializeField] private TextMeshProUGUI text;

    protected override void Start()
    {
        base.Start();
        SetWaveText();
        WaveManager.Instance.OnNextWave += SetWaveText;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        WaveManager.Instance.OnNextWave -= SetWaveText;
    }

    public void SetWaveText()
    {
        text.SetText($"Wave: {WaveManager.Instance.WaveCount}");
    }

    protected override void LoadComponent()
    {
        base.LoadComponent();
        LoadText();
    }

    private void LoadText()
    {
        if (text != null) return;
        text = GetComponentInChildren<TextMeshProUGUI>();
    }
}
