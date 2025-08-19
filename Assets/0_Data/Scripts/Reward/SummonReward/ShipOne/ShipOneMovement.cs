using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShipOneMovement : ObjectMovement<ShipOne>
{
    [SerializeField] private float radius = 12f;
    private Transform shipCtrl;
    private float angle;

    protected override void Start()
    {
        base.Start();
        shipCtrl = GameObject.FindGameObjectWithTag("Player").transform;
    }

    public override Vector3 GetDirMove()
    {
        angle += speed * Time.deltaTime;
        if (angle > 360f) angle -= 360f; // giữ góc trong khoảng 0-360

        // chuyển đổi sang radian để dùng Cos, Sin
        float rad = angle * Mathf.Deg2Rad;
        Vector3 offset = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0) * radius;

        return offset;
    }
    public override void Movement()
    {
        if (parent == null) return;
        transform.parent.position = GetDirMove()+shipCtrl.position;
    }
    protected override void ResetValue()
    {
        base.ResetValue();
        speed = parent.SummonObjData.speed;
    }
}
