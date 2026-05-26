using Godot;
using System;
public enum GameState
{
    Playing,
    Paused,
    Dead
}

public partial class GameManager : Node
{
    public static int highScore = 0;
    public static GameManager Instance;
    Player player;
    public GameState State=GameState.Playing;
    public event Action<GameState> GameStateChanged;
    public float difficulty=1f;
    public override void _Ready()
    {
        Instance=this;
        difficulty =1f;
        player = null;
        GetTree().SceneChanged += OnSceneChanged;  
    }
    public override void _Process(double delta)
    {
        if (State == GameState.Playing)
        {
            if (player==null)
                player = GetTree().CurrentScene.GetNode<Player>("Player");
            difficulty =1f+player.afterburnRatio*5f;

        }
    }
    public static void UpdateHighScore(int score)
    {
        if (score > highScore)
            highScore = score;
    }

    public void SetState(GameState newState)
    {
        State=newState;
        if (State == GameState.Playing)
        {
            GetTree().Paused=false;
        }
        else
        {
            GetTree().Paused=true;
        }
        GameStateChanged?.Invoke(State);
    }
    private void OnSceneChanged()
    {
        player = null;
        difficulty = 1f;
    }
}