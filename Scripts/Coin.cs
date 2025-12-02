using Godot;
using System;
using System.ComponentModel.DataAnnotations.Schema;

public partial class Coin : Area2D
{

	private AnimatedSprite2D anim;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		anim = GetNode<AnimatedSprite2D>("Anim");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void OnCoinBodyEntered(Node2D body)
	{
		if (body is Player)
		{
			anim.Play("Collect");
		}
	}

	public void OnAnimationFinished()
	{
		QueueFree();
	}
}
