using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public abstract class Bar_UI : Singleton<Bar_UI>
{
    [SerializeField] protected Image fillBar;
    [SerializeField] protected TextMeshProUGUI textValue;

    protected abstract float GetFillAmount();
    protected abstract void SetTextBar();

    protected override void Start()
    {
        base.Start();
        UpdateFillBar();
    }

    public void UpdateFillBar()
    {
        if (fillBar == null) return;

        float fillAmount = GetFillAmount();
        fillBar.fillAmount = GetFillAmount();
        SetTextBar();
    }

    #region Load component
    protected override void LoadComponent()
    {
        base.LoadComponent();
        LoadImageFill();
        LoadTextBar();
    }

    private void LoadTextBar()
    {
        if(textValue != null) return;
        textValue = transform.Find("Text ").GetComponent<TextMeshProUGUI>();
    }

    private void LoadImageFill()
    {
        if(fillBar != null) return;
        fillBar = transform.Find("Fill").GetComponent<Image>();
    }
    #endregion
}
