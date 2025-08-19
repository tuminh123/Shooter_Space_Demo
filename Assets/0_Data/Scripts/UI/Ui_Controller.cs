using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Ui_Controller : MonoClassBase
{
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
