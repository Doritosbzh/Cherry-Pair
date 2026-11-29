using UnityEngine;

public class PressurePlate : Activator
{
    [SerializeField] AudioClip sound;

    private Vector3 startScale;
    private Vector3 startPos;

    private void Awake()
    {
        startPos = transform.position;
    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        base.OnTriggerEnter2D(other);
        transform.position = new Vector3(startPos.x, startPos.y - 0.2f, startPos.z);
        //play sound
    }

    protected override void OnTriggerExit2D(Collider2D other)
    {
        base.OnTriggerExit2D(other);

        transform.position = startPos;
        //play sound
    }
}
