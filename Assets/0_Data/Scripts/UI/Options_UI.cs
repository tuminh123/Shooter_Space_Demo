using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Options_UI : Singleton<Options_UI>
{
    [SerializeField]private TextMeshProUGUI musicVolumText;
    [SerializeField]private TextMeshProUGUI fxVolumText;
    protected override void Awake()
    {
        base.Awake();
        /*musicVolumText = transform.Find("MusicVolumText").GetComponent<TextMeshProUGUI>();
        fxVolumText = transform.Find("FxVolumText").GetComponent<TextMeshProUGUI>();*/

        transform.Find("MusicButtonDeduct").GetComponent<Button>().onClick.AddListener(() =>
        {
            MusicManger.Instance.DownVolume();
        });
        transform.Find("MusicButtonAdd").GetComponent<Button>().onClick.AddListener(() =>
        {
            MusicManger.Instance.UpVolume();
        });
        transform.Find("FXButtonDeduct").GetComponent<Button>().onClick.AddListener(() =>
        {
            SoundManager.Instance.DownVolume();
        });
        transform.Find("FXButtonAdd").GetComponent<Button>().onClick.AddListener(() =>
        {
            SoundManager.Instance.UpVolume();
        });
        transform.Find("MainMenuButton").GetComponent<Button>().onClick.AddListener(() =>
        {

        });
        transform.Find("QuitGameButton").GetComponent<Button>().onClick.AddListener(() =>
        {

        });
        transform.Find("CloseButton").GetComponent<Button>().onClick.AddListener(() =>
        {
            Hide();
        });

        Hide();
    }

    protected override void Start()
    {
        base.Start();
        UpdateFxText();
        UpdateMusicText();

        SoundManager.Instance.OnSoundClick += UpdateFxText;
        MusicManger.Instance.OnSoundClick += UpdateMusicText;
    }
    protected override void OnDestroy()
    {
        base.OnDestroy();
        SoundManager.Instance.OnSoundClick -= UpdateFxText;
        MusicManger.Instance.OnSoundClick -= UpdateMusicText;
    }

    public void UpdateFxText()
    {
        fxVolumText.SetText(Mathf.RoundToInt(SoundManager.Instance.GetVolume()*10).ToString());
    }
    public void UpdateMusicText()
    {
        musicVolumText.SetText(Mathf.RoundToInt(MusicManger.Instance.GetVolume() * 10).ToString());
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
}
