using Godot;
using System;

public partial class GameOver : Control

{
	// Called when the node enters the scene tree for the first time.
	AnimationPlayer animation;
	MenuButton okay;
	MenuButton retry;
	public override void _Ready()
	{
		this.Visible=false;
		animation=GetNode<AnimationPlayer>("AnimationPlayer");
		okay=GetNode<MenuButton>("Okay");
		retry=GetNode<MenuButton>("Retry");

		okay.Pressed+= OnOkay;
		retry.Pressed+= OnRetry;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void Animation()
	{
		this.Visible=true;
		animation.Play("drop");
	}
	private void OnOkay()
	{
		GetTree().ChangeSceneToFile("res://Scenes/Title.tscn");
	}
	private void OnRetry()
	{
		GetTree().ChangeSceneToFile("res://Scenes/Level.tscn");
	}
}
