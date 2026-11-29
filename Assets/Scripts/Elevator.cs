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
    private Sequence seq;
    #endregion //Variables


    #region Functions
    #region Initialization
    void Awake()
    {
        StartPosition = transform.position;
        seq = DOTween.Sequence()
            .AppendInterval(delayBetweenMoves).Append(transform.DOMove(destination, time))
            .AppendInterval(delayBetweenMoves).Append(transform.DOMove(StartPosition, time))
            .SetLoops(-1, LoopType.Restart).Pause();
    }

    private void Start()
    {
        activator.OnTriggerActivated += OnActivated;
        activator.OnTriggerReleased += OnReleased;
    }

    private void OnDestroy()
    {
        activator.OnTriggerActivated -= OnActivated;
        activator.OnTriggerReleased -= OnReleased;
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

    public void OnActivated()
    {
        seq.Play();
    }

    public void OnReleased()
    {
        seq.Pause();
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
