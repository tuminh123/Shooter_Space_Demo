using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonStart : ButtonBase
{
    public override void OnButtonClick()
    {
        GameSceneManager.Load(GameSceneManager.SceneType.GameScene);
    }
}
