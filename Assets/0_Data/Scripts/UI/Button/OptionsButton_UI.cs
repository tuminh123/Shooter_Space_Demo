using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OptionsButton_UI : ButtonBase
{
    public override void OnButtonClick()
    {
        Options_UI.Instance.Show();
    }
}
