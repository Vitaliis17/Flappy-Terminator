using UnityEngine;

public class Jumper
{
    private readonly float _force;

    public Jumper(float force)
        => _force = force;

    public void Jump(Rigidbody2D rigidbody)
        => rigidbody.velocity = Vector2.up * _force;
}