using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Activator : MonoBehaviour
{
    #region Variables

    protected int bodiesInTrigger = 0;
    public bool IsActive => bodiesInTrigger > 0;

    public event Action OnTriggerActivated = null;
    public event Action OnTriggerReleased = null;

    #endregion //Variables



    #region Functions

    /// <summary>
    /// calls OnTriggerActivated only when something activates it and it was NOT active before.
    /// </summary>
    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        bodiesInTrigger++;
        if (bodiesInTrigger == 1)
            CallTriggerActivated();

#if UNITY_EDITOR
        Debug.Log($"Activator {name} triggeredEnter, active status '{IsActive}', active amount '{bodiesInTrigger}'");
#endif //UNITY_EDITOR
    }

    /// <summary>
    /// calls OnTriggerReleased only when something leaves the trigger and there is nothing left in it.
    /// </summary>
    protected virtual void OnTriggerExit2D(Collider2D other)
    {
        bodiesInTrigger--;
        if (bodiesInTrigger == 0)
            CallTriggerReleased();
#if UNITY_EDITOR
        Debug.Log($"Activator {name} triggeredExit, active status '{IsActive}', active amount '{bodiesInTrigger}'");
#endif //UNITY_EDITOR
    }

    protected void CallTriggerActivated()
    {
        OnTriggerActivated?.Invoke();
    }

    protected void CallTriggerReleased()
    {
        OnTriggerReleased?.Invoke();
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
