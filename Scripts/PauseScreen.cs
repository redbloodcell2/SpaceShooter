using Godot;
using System;

public partial class PauseScreen : Control
{
	MenuButton continueBut;
	MenuButton retry;
	MenuButton quit;
	public override void _Ready()
	{
		ProcessMode = Node.ProcessModeEnum.Always;
		Visible=false;
		continueBut=GetNode<MenuButton>("Continue");
		retry=GetNode<MenuButton>("Retry");
		quit=GetNode<MenuButton>("Quit");
		GameManager.Instance.GameStateChanged+=OnStateChanged;
		continueBut.Pressed+= OnContinue;
		retry.Pressed+= OnRetry;
		quit.Pressed+= OnQuit;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	public override void _ExitTree()
	{
		if (GameManager.Instance != null)
			GameManager.Instance.GameStateChanged -= OnStateChanged;
	}
	private void OnContinue()
	{

		if(GameManager.Instance.State==GameState.Paused)
		{
			GameManager.Instance.SetState(GameState.Playing);
		}
	}
	private void OnRetry()
	{
		GetTree().ChangeSceneToFile("res://Scenes/Level.tscn");
	}
	private void OnQuit()
	{
		GetTree().ChangeSceneToFile("res://Scenes/Title.tscn");
	}
	private void OnStateChanged(GameState State)
	{
		if ((GameState)State == GameState.Paused)
		{
			Show();
		}
		else
		Hide();
	}
}
