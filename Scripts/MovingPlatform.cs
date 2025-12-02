using Godot;
using System;

public partial class MovingPlatform : Node2D
{
	private readonly float WAIT_DURATION = 1.0f;
	private AnimatableBody2D animatableBody;
	
	private Vector2 follow = Vector2.Zero;
	private int platformCenter = 8;
	
	[Export] public float moveSpeed = 3.0f;
	[Export] public int distance = 192;
	[Export] public bool moveHorizontal = true;	
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		animatableBody = GetNode<AnimatableBody2D>("Platform");
		MovePlatform();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
		animatableBody.Position = animatableBody.Position.Lerp(follow, 0.5f);
	}
	
	public void MovePlatform()
	{
		var moveDirection = moveHorizontal 
			? Vector2.Right * distance 
			: Vector2.Up * distance;
			
		float duration = moveDirection.Length() / (moveSpeed * platformCenter);
		
		var platformTween = GetTree()
			.CreateTween()
			.SetLoops()
			.SetTrans(Tween.TransitionType.Linear)
			.SetEase(Tween.EaseType.InOut);
			
		platformTween.TweenProperty(this, "follow", moveDirection, duration)
			.SetDelay(WAIT_DURATION);
			
		platformTween.TweenProperty(this, "follow", Vector2.Zero, duration)
			.SetDelay(duration + WAIT_DURATION);
	}
}
