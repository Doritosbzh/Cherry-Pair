using UnityEngine;

public class Lever : Activator
{
    [SerializeField] AudioClip sound;

    [SerializeField] private SpriteRenderer indicatorSprite;

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        bodiesInTrigger = (bodiesInTrigger >= 1) ? 0 : 1;
        if (IsActive)
        {
            indicatorSprite.color = Color.green;
            CallTriggerActivated();
        }
        else
        {
            CallTriggerReleased();
            indicatorSprite.color = Color.red;
        }
        //play sound
    }

    protected override void OnTriggerExit2D(Collider2D other)
    {
        //not lowering bodies in trigger, intentional because lever flips his state only on enters.
    }
}
