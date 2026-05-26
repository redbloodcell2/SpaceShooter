using Godot;
using System;

public partial class TitleScreen : Control
{
	Label highScore;
	MenuButton startButton;
	MenuButton quitButton;
	public override void _Ready()
	{
		GameManager.Instance.State=GameState.Dead;
		if(GetTree().Paused==true)
		{
			GetTree().Paused=false;
		}
		startButton=GetNode<MenuButton>("Start");
		quitButton=GetNode<MenuButton>("Quit");
		highScore=GetNode<Label>("HighScore");

		startButton.Pressed += OnStart;
		quitButton.Pressed += OnQuit;
		highScore.Text="High Score: "+GameManager.highScore;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void OnStart()
	{
		GetTree().ChangeSceneToFile("res://Scenes/Level.tscn");
	}

	private void OnQuit()
	{
		GetTree().CallDeferred("quit");
	}
}
