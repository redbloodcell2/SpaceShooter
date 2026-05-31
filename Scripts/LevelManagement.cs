using Godot;
using System.Threading;

public partial class LevelManagement : Node2D
{
    Player player;
    Label scoreLabel;
    GameOver gameOver;
    TextureRect healthDigit;
    PauseScreen gamePause;
    Texture2D[] digits;
    Parallax2D bg;
    TextureProgressBar afterburnBar;
    Label distanceLabel;
    float distance=0f;
    float levelLength=5000f;

    public override void _Ready()
    {
        GameManager.Instance.State=GameState.Playing;
        player=GetNode<Player>("Player");
        scoreLabel=GetNode<Label>("OverlayUI/Score");
        gameOver=GetNode<GameOver>("DeathOverlay/GameOver");
		healthDigit=GetNode<TextureRect>("OverlayUI/HealthDigit");
        bg=GetNode<Parallax2D>("ParallaxBackground");
        afterburnBar=GetNode<TextureProgressBar>("OverlayUI/AfterburnIndicator");
        distanceLabel=GetNode<Label>("OverlayUI/Distance");

        gameOver.Visible=false;

        player.PlayerDied += GameOver;
        player.HealthChange += UpdateHealthUI;
        player.PauseChange += OnPause;

        digits=new Texture2D[10];
		 for (int i = 0; i < 10; i++)
		{
			digits[i] = GD.Load<Texture2D>($"res://kenney_space-shooter-redux/PNG/UI/numeral{i}.png");
		}
        UpdateHealthUI(GameManager.Instance.maxHealth);
    }

    public override void _Process(double delta)
    {
        distance += player.shipSpeed * (float)delta/100f;
        distanceLabel.Text = "Distance: "+((int)(levelLength-distance)).ToString() + "mkm";
        scoreLabel.Text = "Score: " + player.score;
        var scroll=bg.Autoscroll;
        scroll.Y=player.shipSpeed;
        bg.Autoscroll=scroll;
        afterburnBar.Value=player.afterburnRatio*100;
    }

    	void GameOver(int score)
	{
        GameManager.Instance.State=GameState.Dead;
		player.invincible=false;
		gameOver.Visible=true;
		GameManager.UpdateHighScore(player.score);
		gameOver.Animation();
		GetTree().Paused=true;
        //GD.Print(GetNode<MeteorSpawnTimer>("MeteorSpawn").WaitTime);

	}
    	void UpdateHealthUI(int health)
	{
		healthDigit.Texture=digits[health];
	}

    void OnPause()
    {
        	if(GameManager.Instance.State==GameState.Playing)
			{
				GameManager.Instance.SetState(GameState.Paused);
			}
			else if(GameManager.Instance.State==GameState.Paused)
			{
				GameManager.Instance.SetState(GameState.Playing);
			}
    }

}
