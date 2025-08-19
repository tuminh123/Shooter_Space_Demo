using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShipCtrl : ObjectParent<ShipCtrl>
{
    [SerializeField] private ShipHealth shipHealth;
    [SerializeField] private ShipShooting shipShooting;
    [SerializeField] private ShipMovement shipMovement;
    [SerializeField] private ShipStat shipStat;

    //[SerializeField] RewardData rewardData;

    //get
    public ShipHealth ShipHealth => shipHealth;
    public ShipStat ShipStat => shipStat;
    public ShipShooting ShipShooting => shipShooting;
    public ShipMovement ShipMovement => shipMovement;

    //Clamp Player
    private Camera cam;
    private float halfWidth;
    private float halfHeight;

    protected override void Start()
    {
        base.Start();
        SetPlayerClamp();

    }

    private void Update()
    {
        PlayerClamping();
    }

    public float GetShipMaxHealth()
    {
        if (shipStat == null) return 0;
        return shipStat.MaxHealth;
    }
    public float GetShipSpeed()
    {
        if (shipStat == null) return 0;
        return shipStat.Speed;
    }

    #region Player Clamp
    private void SetPlayerClamp()
    {
        cam = Camera.main;

        // Lấy biên trên/dưới/trái/phải của camera ở toạ độ thế giới
        Vector3 screenBottomLeft = cam.ViewportToWorldPoint(new Vector3(0, 0, transform.position.z - cam.transform.position.z));
        Vector3 screenTopRight = cam.ViewportToWorldPoint(new Vector3(1, 1, transform.position.z - cam.transform.position.z));

        halfWidth = GetComponentInChildren<SpriteRenderer>().bounds.extents.x;
        halfHeight = GetComponentInChildren<SpriteRenderer>().bounds.extents.y;
    }

    private void PlayerClamping()
    {

        // Lấy biên hiện tại
        Vector3 bottomLeft = cam.ViewportToWorldPoint(new Vector3(0, 0, transform.position.z - cam.transform.position.z));
        Vector3 topRight = cam.ViewportToWorldPoint(new Vector3(1, 1, transform.position.z - cam.transform.position.z));

        // Vị trí hiện tại
        Vector3 pos = transform.position;

        // Clamp X và Y theo biên camera trừ kích thước tàu
        pos.x = Mathf.Clamp(pos.x, bottomLeft.x + halfWidth, topRight.x - halfWidth);
        pos.y = Mathf.Clamp(pos.y, bottomLeft.y + halfHeight, topRight.y - halfHeight);

        transform.position = pos;
    }

    #endregion

    #region Load Component
    protected override void LoadComponent()
    {
        base.LoadComponent();
        LoadShipHealth();
        LoadShipStat();
        LoadShipShooting();
        LoadShipMovement();
    }

    private void LoadShipMovement()
    {
        if(shipMovement != null) return;
        shipMovement = GetComponentInChildren<ShipMovement>();
    }

    private void LoadShipShooting()
    {
        if(shipShooting != null) return;
        shipShooting = GetComponentInChildren<ShipShooting>();
    }

    private void LoadShipStat()
    {
        if(shipStat != null) return;
        shipStat = GetComponent<ShipStat>();
    }

    private void LoadShipHealth()
    {
        if (shipHealth != null) return;
        shipHealth = GetComponentInChildren<ShipHealth>();
    }
    #endregion
}

