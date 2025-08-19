using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ButtonQuit : ButtonBase
{
    public override void OnButtonClick()
    {
        Application.Quit();
        Debug.Log("Application Quit");
    }
}
