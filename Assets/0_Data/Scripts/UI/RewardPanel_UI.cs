using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RewardPanel_UI : Singleton<RewardPanel_UI>
{
    [SerializeField] private ButtonReward[] buttonRewards;
    [SerializeField] private ShipCtrl shipCtrl;
    [SerializeField] private RewardData[] rewardDatas;

    //get
    public ShipCtrl ShipCtrl => shipCtrl;
    protected override void Start()
    {
        base.Start();
        Hide();
        shipCtrl.ShipStat.GetLevelSystem().OnLevelUp += RewardPanel_UI_OnLevelUp;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        shipCtrl.ShipStat.GetLevelSystem().OnLevelUp -= RewardPanel_UI_OnLevelUp;
    }

    private void RewardPanel_UI_OnLevelUp()
    {
        SetRewardData();
    }

    public void SetRewardData()
    {
        Debug.Log("Run");
        Show();
        if (buttonRewards.Length <= 0) return;
        for (int i = 0; i < buttonRewards.Length; i++)
        {
            buttonRewards[i].SetRewardData(GetRandomRewardData());

            if (buttonRewards[i].RewardData.rewardType == RewardType.UpgradeStat)
            {
                buttonRewards[i].OnClicked += HealthBar_UI.Instance.UpdateFillBar;
            }

            buttonRewards[i].OnClicked += Hide;
           
        }
    }
    public RewardData GetRandomRewardData()
    {
        int index = Random.Range(0, rewardDatas.Length);
        return rewardDatas[index];
    }
    public void Show()
    {
        gameObject.SetActive(true);
        Time.timeScale = 0f;
    }
    public void Hide()
    {
        gameObject.SetActive(false);
        Time.timeScale = 1f;
    }

    #region Load component
    protected override void LoadComponent()
    {
        base.LoadComponent();
        LoadRewardButtons();
        LoadRewardDatas();
    }

    private void LoadRewardDatas()
    {
        if (rewardDatas.Length > 0) return;
        rewardDatas = Resources.LoadAll<RewardData>("Reward");
    }

    private void LoadRewardButtons()
    {
        if (buttonRewards.Length > 0) return;
        buttonRewards = transform.Find("button_reward").GetComponentsInChildren<ButtonReward>();
    }
    #endregion
}
