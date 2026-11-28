using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D)), RequireComponent(typeof(SpriteRenderer))]
public class Activator : MonoBehaviour
{
    #region Variables
    public bool IsActive { get; protected set; } = false;

    public event Action OnTriggered = null;

    protected SpriteRenderer sprite;
    #endregion //Variables



    #region Functions
    public void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
    }

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        IsActive = true;
        sprite.enabled = false;
        OnTriggered?.Invoke();
    }


    #region Utils
    /// <summary>
    /// Check if any activators in a list are active.
    /// </summary>
    /// <returns></returns>
    public static bool AnyActive(IEnumerable<Activator> list)
    {
        foreach (var a in list)
            if (a != null && a.IsActive) return true;
        return false;
    }

#if UNITY_EDITOR
    /// <param name="target">The object listening to that activator</param>
    public void DrawLinks(Vector3 target)
    {
        Gizmos.color = Color.blueViolet;
        Gizmos.DrawLine(target, transform.position);
    }

    /// <param name="target">The object listening to those activators</param>
    public static void DrawLinks(Vector3 target, IEnumerable<Activator> list)
    {
        Gizmos.color = Color.blueViolet;
        foreach (var a in list)
            if (a != null) Gizmos.DrawLine(target, a.transform.position);
    }
#endif //UNITY_EDITOR
    #endregion //Utils
    #endregion //Functions
}
