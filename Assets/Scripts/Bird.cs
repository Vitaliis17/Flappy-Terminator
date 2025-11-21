using UnityEngine;
using System;

[RequireComponent(typeof(Rigidbody2D))]
public class Bird : MonoBehaviour
{
    [SerializeField] private float _jumpingForce;

    [SerializeField] private ButtonClickHandler _jumpingClickHandler;
    [SerializeField] private TriggerCollisionTracker _triggerCollisionTracker;

    private Jumper _jumper;
    private Rigidbody2D _rigidbody;

    public Action Died;

    private void Awake()
    {
        _jumper = new(_jumpingForce);

        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        _jumpingClickHandler.Pressed += Jump;
        _triggerCollisionTracker.Triggered += Die;
    }

    private void OnDisable()
    {
        _jumpingClickHandler.Pressed -= Jump;
        _triggerCollisionTracker.Triggered -= Die;
    }

    public void Activate()
    {
        gameObject.SetActive(true);
        transform.position = Vector3.zero;
    }

    private void Jump()
        => _jumper.Jump(_rigidbody);

    private void Die()
    {
        Died?.Invoke();
        gameObject.SetActive(false);
    }
}