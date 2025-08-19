using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonMenu : ButtonBase
{
    public override void OnButtonClick()
    {
        GameSceneManager.Load(GameSceneManager.SceneType.MainMenu);
    }
}
