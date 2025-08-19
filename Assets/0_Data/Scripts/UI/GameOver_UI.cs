using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOver_UI : Singleton<GameOver_UI>
{
    [SerializeField] private TextMeshProUGUI waveSurvivedText;
    protected override void Awake()
    {
        base.Awake();
        transform.Find("Retry").GetComponent<Button>().onClick.AddListener(() =>
        {
            GameSceneManager.Load(GameSceneManager.SceneType.GameScene);
            
        });
        transform.Find("Main Menu").GetComponent<Button>().onClick.AddListener(() =>
        {
            GameSceneManager.Load(GameSceneManager.SceneType.MainMenu);
        });
        Hide();
    }
    public void Show()
    {
        gameObject.SetActive(true);
        waveSurvivedText.SetText($"You survived after {WaveManager.Instance.WaveCount} waves!");
        Time.timeScale = 0f;
    }
    public void Hide()
    {
        gameObject.SetActive(false);
        Time.timeScale = 1f;
    }

    protected override void LoadComponent()
    {
        base.LoadComponent();
        LoadText();
    }

    private void LoadText()
    {
        if(waveSurvivedText != null) return;
        waveSurvivedText = transform.Find("wave_text").GetComponent<TextMeshProUGUI>();
    }
}
