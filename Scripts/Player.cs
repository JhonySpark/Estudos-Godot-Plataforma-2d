using Godot;
using System;

public partial class Player : CharacterBody2D
{
	public const float Speed = 100.0f;
	public const float JumpVelocity = -300.0f;
	public AnimatedSprite2D animatedSprite;
	private bool isJumping;

	public override void _Ready()
	{
		animatedSprite = GetNode<AnimatedSprite2D>("Anim");
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
			isJumping = true;
		}
		else
			isJumping = false;

		// Handle Jump.
		if (Input.IsActionJustPressed("ui_accept") && IsOnFloor())
			velocity.Y = JumpVelocity;

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		Vector2 direction = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
		if (direction != Vector2.Zero)
		{
			velocity.X = direction.X * Speed;

			if (direction.X != 0)
				animatedSprite.FlipH = direction.X < 0;

			if (!isJumping && IsOnFloor())
				animatedSprite.Play("run");
			else if (isJumping)
				animatedSprite.Play("jump");
		}
		else if (isJumping)
			animatedSprite.Play("jump");
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
			animatedSprite.Play("idle");
		}

		Velocity = velocity;
		MoveAndSlide();
	}
}
