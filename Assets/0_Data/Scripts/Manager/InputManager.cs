using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManager : Singleton<InputManager>
{
    private float xInput;
    private float yInput;

    //get
    public float XInput => xInput;
    public float YInput => yInput;

    private void Update()
    {
        HandleMoveInput();
    }

    private void HandleMoveInput()
    {
        xInput = Input.GetAxisRaw(Const.HORIZONTAL);
        yInput = Input.GetAxisRaw(Const.VERTICAL);
    }
}
