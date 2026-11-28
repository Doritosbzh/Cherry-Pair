using UnityEngine;

public class PressurePlate : Activator
{
    [SerializeField] AudioClip sound;


    protected override void OnTriggerEnter2D(Collider2D other)
    {
        base.OnTriggerEnter2D(other);

        //play sound
    }
}
