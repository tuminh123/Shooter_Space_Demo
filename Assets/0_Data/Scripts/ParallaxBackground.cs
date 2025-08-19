using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParallaxBackground : MonoClassBase
{
    [SerializeField] private float speed;
    private float backgroundImageHeight;

    protected override void Awake()
    {
        base.Awake();
        Sprite sprite = GetComponent<SpriteRenderer>().sprite;
        backgroundImageHeight = sprite.texture.height/sprite.pixelsPerUnit;
    }
    private void Update()
    {
        float moveY = speed * Time.deltaTime;
        transform.position += new Vector3(0, moveY);

        if(Mathf.Abs(transform.position.y) - backgroundImageHeight > 0)
        {
            transform.position = new Vector3(transform.position.x, 0f);
        }
    }
}
