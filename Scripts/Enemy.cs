using Godot;
using System;

public partial class Enemy : CharacterBody2D
{
	public const float Speed = 30.0f;

	private float direction = -1;

	private RayCast2D rayCast;
	private Sprite2D sprite;

	public override void _Ready()
	{
		rayCast = GetNode<RayCast2D>("RayCast");
		sprite = GetNode<Sprite2D>("Texture");
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		// Add the gravity.
		if (!IsOnFloor())
			velocity += GetGravity() * (float)delta;

		if (rayCast.IsColliding())
		{
			direction *= -1;
			rayCast.RotationDegrees = direction < 0 ? 0 : 180;
			sprite.FlipH = direction > 0;
		}

		if (direction != 0)
			velocity.X = direction * Speed;
		else
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);

		Velocity = velocity;
		MoveAndSlide();
	}
}
