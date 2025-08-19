using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public abstract class ButtonBase : MonoClassBase
{
    protected Button button;
    protected override void Awake()
    {
        base.Awake();
        button = transform.GetComponent<Button>();
    }

    protected override void Start()
    {
        base.Start();
        button.onClick.AddListener(OnButtonClick);
    }

    public abstract void OnButtonClick();

}
