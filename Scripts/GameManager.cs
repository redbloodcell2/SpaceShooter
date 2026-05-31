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
    public float speed = 750f;
    public float maxAfterburn = 100f;
    public float afterburnDecreaseRate = 2f;
    public float bulletSpeed = 1000f;
    public int maxHealth = 4;
    public float shootInterval = 0.25f;
    public float aftbrnBonus=500f;
    public int[] maxButtonPress={5,5,5,5,5};
    public int[] buttonPressed= new int[5];
    public float shipSpeed=300f;
    public float bgspeed=300f;
    public int money=0;
    public static int highScore = 0;
    public static GameManager Instance;
    Player player;
    public GameState State=GameState.Playing;
    public event Action<GameState> GameStateChanged;
    public override void _Ready()
    {
        Instance=this;
        player = null;
        GetTree().SceneChanged += OnSceneChanged;  
    }
    public override void _Process(double delta)
    {
        if (State == GameState.Playing)
        {
            if (player==null)
                player = GetTree().CurrentScene.GetNode<Player>("Player");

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
    }

public void UpgradeManeuver()
	{
		speed=speed*1.15f;
	}
	public void UpgradeGun()
	{
		shootInterval=shootInterval*0.85f;
        bulletSpeed=bulletSpeed*1.2f;
	}
	public void UpgradeHealth()
	{
		maxHealth=(maxHealth>8)?maxHealth=9:maxHealth+1;
	}
	public void UpgradeAftbrnMax()
	{
		maxAfterburn=maxAfterburn*1.3f;
	}
	public void UpgradeAftbrnRateEff()
	{
		afterburnDecreaseRate=afterburnDecreaseRate*0.85f;
        aftbrnBonus=aftbrnBonus*1.5f;
	}
}