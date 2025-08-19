using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ExpBar_UI : Bar_UI
{
    [SerializeField] private ShipCtrl shipCtrl;
    [SerializeField] private TextMeshProUGUI levelText;

    protected override void Awake()
    {
        base.Awake();
        //SetLevelText();
    }

    protected override void Start()
    {
        base.Start();
        SetLevelText();

        shipCtrl.ShipStat.GetLevelSystem().OnExpChange += UpdateFillBar;
        shipCtrl.ShipStat.GetLevelSystem().OnLevelUp += SetLevelText;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        shipCtrl.ShipStat.GetLevelSystem().OnExpChange -= UpdateFillBar;
        shipCtrl.ShipStat.GetLevelSystem().OnLevelUp -= SetLevelText;
    }

    protected override float GetFillAmount()
    {
        return shipCtrl.ShipStat.GetLevelSystem().GetExpNormalized();
    }

    protected override void SetTextBar()
    {
        string path = $"{shipCtrl.ShipStat.GetLevelSystem().GetCurrentExp()} / {shipCtrl.ShipStat.GetLevelSystem().GetExpToNextLevel()}";
        textValue.SetText(path);
    }
    private void SetLevelText()
    {
        levelText.SetText($"Level: {shipCtrl.ShipStat.GetLevelSystem().GetCurrentLevel()}");
    }

    protected override void LoadComponent()
    {
        base.LoadComponent();
        levelText = transform.Find("LevelText").GetComponent<TextMeshProUGUI>();
    }
}
