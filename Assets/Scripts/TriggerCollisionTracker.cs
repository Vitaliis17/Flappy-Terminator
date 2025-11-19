using UnityEngine;
using System;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class TriggerCollisionTracker : MonoBehaviour
{
    public Action Triggered;

    private void Awake()
        => GetComponent<Collider2D>().isTrigger = true;

    private void OnTriggerEnter2D(Collider2D collision)
        => Triggered?.Invoke();
}