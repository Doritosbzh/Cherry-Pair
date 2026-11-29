using System;
using UnityEditor;
using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] private float time = 2f;
    [SerializeField] private Activator activator;
    [SerializeField] private GameObject door;

    private float progress = 0f;

    private Action behavior = null;

    private Vector3 originalScale;
    private Vector3 originalPosition;

    private Vector3 startScale;
    private Vector3 startPosition;

    private void Awake()
    {
        originalScale = door.transform.localScale;
        originalPosition = door.transform.position;
    }

#if UNITY_EDITOR
    public void OnValidate()
    {
        if (activator == null)
            Debug.LogError($"Door {name} needs an activator");
    }
#endif

    public void Start()
    {
        activator.OnTriggerActivated += OpenDoor;
        activator.OnTriggerReleased += CloseDoor;
    }

    public void OpenDoor()
    {
        startScale = door.transform.localScale;
        startPosition = door.transform.position;
        progress = 0f;

        behavior = () =>
        {
            progress += Time.deltaTime / time;
            progress = Mathf.Clamp01(progress);

            door.transform.localScale = Vector3.Lerp(
                startScale,
                new Vector3(originalScale.x, 0, originalScale.z),
                progress
            );

            door.transform.position = Vector3.Lerp(
                startPosition,
                transform.position,
                progress
            );

            if (progress >= 1f)
                behavior = null;
        };
    }

    public void CloseDoor()
    {
        startScale = door.transform.localScale;
        startPosition = door.transform.position;
        progress = 0f;

        behavior = () =>
        {
            progress += Time.deltaTime / time;
            progress = Mathf.Clamp01(progress);

            door.transform.localScale = Vector3.Lerp(
                startScale,
                originalScale,
                progress
            );

            door.transform.position = Vector3.Lerp(
                startPosition,
                originalPosition,
                progress
            );

            if (progress >= 1f)
                behavior = null;
        };
    }

    public void Update()
    {
        behavior?.Invoke();
    }

    public void OnTriggerOpen()
    {
        OpenDoor();
    }

    public void OnTriggerClose()
    {
        CloseDoor();
    }

    public void OnDestroy()
    {
        activator.OnTriggerActivated -= OpenDoor;
        activator.OnTriggerReleased -= CloseDoor;
    }

    public void OnDrawGizmos()
    {
        activator.DrawLinks(transform.position);
    }
}