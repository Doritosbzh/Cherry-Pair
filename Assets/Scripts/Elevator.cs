using System;
using UnityEngine;
using DG.Tweening;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D)), DisallowMultipleComponent]
public class Elevator : MonoBehaviour
{
    #region Variables

    [SerializeField] private Vector3 destination;
    private Vector3 StartPosition;
    [SerializeField] private float time = 2f;

    [SerializeField] private float delayBetweenMoves = 1f;
    [SerializeField] private Activator activator;
    private bool activated = false;
    #endregion //Variables


    #region Functions
    #region Initialization
    void Awake()
    {
        StartPosition = transform.position;
    }

    private void Start()
    {
        activator.OnTriggered += OnActivated;
    }

    private void OnDestroy()
    {
        if (!activated)
            activator.OnTriggered -= OnActivated;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (activator == null)
        {
            Debug.LogError($"The Elevator '{name}' needs an activator");
        }
    }
#endif //UNITY_EDITOR
    #endregion //Initialization

    private void UpNDown()
    {
        DOTween.Sequence()
            .AppendInterval(delayBetweenMoves).Append(transform.DOMove(destination, time))
            .AppendInterval(delayBetweenMoves).Append(transform.DOMove(StartPosition, time))
            .SetLoops(-1, LoopType.Restart);
    }

    public void OnActivated()
    {
        activator.OnTriggered -= OnActivated;
        activated = true;
        UpNDown();
    }

    #region Utils
#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.darkRed;
        Gizmos.DrawCube(destination, transform.localScale);
        if (activator != null)
            activator.DrawLinks(transform.position);
    }
#endif //UNITY_EDITOR
    #endregion //Utils
    #endregion //Funcitons
}
