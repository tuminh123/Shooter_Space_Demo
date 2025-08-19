
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ButtonReward : ButtonBase
{
    public event System.Action OnClicked;

    [SerializeField] private TextMeshProUGUI deception;
    [SerializeField] private Image icon;
    [SerializeField] private RewardData rewardData;

    //get
    public RewardData RewardData => rewardData;

    public void SetRewardData(RewardData rewardData)
    {
        this.rewardData = rewardData;
        SetRewardButton();
    }

    public void SetRewardButton()
    {
        if (deception == null || icon == null) return;
        deception.SetText(rewardData.description);
        icon.sprite = rewardData.icon;
    }

    public override void OnButtonClick()
    {
        if(rewardData == null) return;
        rewardData.ApplyReward(RewardPanel_UI.Instance.ShipCtrl);

        OnClicked?.Invoke();
    }

    #region Load component

    protected override void LoadComponent()
    {
        base.LoadComponent();
        LoadIcon();
        LoadText();
    }

    private void LoadIcon()
    {
        if (icon != null) return;
        icon = transform.Find("icon").GetComponentInChildren<Image>();
    }

    private void LoadText()
    {
        if (deception != null) return;
        deception = GetComponentInChildren<TextMeshProUGUI>();
    }
    #endregion
}
