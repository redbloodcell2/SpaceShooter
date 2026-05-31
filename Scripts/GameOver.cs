using Godot;
using System;

public partial class GameOver : Control

{
	// Called when the node enters the scene tree for the first time.
	AnimationPlayer animation;
	MenuButton shop;
	MenuButton quit;
	public override void _Ready()
	{
		this.Visible=false;
		animation=GetNode<AnimationPlayer>("AnimationPlayer");
		shop=GetNode<MenuButton>("Shop");
		quit=GetNode<MenuButton>("Quit");

		shop.Pressed+= OnShop;
		quit.Pressed+= OnQuit;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void Animation()
	{
		Visible=true;
		animation.Play("drop");
	}
	private void OnShop()
	{
		GameManager.Instance.SetState(GameState.Paused);
		GetTree().ChangeSceneToFile("res://Scenes/Shop.tscn");
	}
	private void OnQuit()
	{
		GetTree().ChangeSceneToFile("res://Scenes/Title.tscn");
	}
}
