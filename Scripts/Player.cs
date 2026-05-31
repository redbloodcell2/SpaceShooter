using Godot;
using System.Threading;

public partial class Player : CharacterBody2D
{
	Godot.Timer iframes;
	AnimatedSprite2D damageOverlay;
	Godot.Timer shootTimer;
	Marker2D marker;
	Area2D hitBox;
	PackedScene bulletScene = GD.Load<PackedScene>("res://Scenes/Bullet.tscn");
	float speed;
	public float bulletSpeed;
	public bool invincible=false;
	public int score=0;
	int maxHealth;
	int health;
	public float afterburn=0f;
    float maxAfterburn;
	float aftbrnBonus;
	float afterburnDecreaseRate;
	public float shipSpeed;
	float bgSpeed;
	public float afterburnRatio=0;
	[Signal] public delegate void PlayerDiedEventHandler(int scr);
	[Signal] public delegate void HealthChangeEventHandler(int health);
	[Signal] public delegate void PauseChangeEventHandler();

	public override void _Ready()
	{
		speed=GameManager.Instance.speed;
		bulletSpeed=GameManager.Instance.bulletSpeed;
		maxHealth=GameManager.Instance.maxHealth;
		maxAfterburn=GameManager.Instance.maxAfterburn;
		aftbrnBonus=GameManager.Instance.aftbrnBonus;
		afterburnDecreaseRate=GameManager.Instance.afterburnDecreaseRate;
		shipSpeed=GameManager.Instance.shipSpeed;
		bgSpeed = GameManager.Instance.bgspeed;


		ProcessMode = Node.ProcessModeEnum.Always;

		GetNode<AnimatedSprite2D>("AnimatedSprite2D").Play("thrusters");
		damageOverlay=GetNode<AnimatedSprite2D>("DamageSprite");
		shootTimer = GetNode<Godot.Timer>("ShootTimer");
		marker= GetNode<Marker2D>("Marker2D");
		hitBox=GetNode<Area2D>("HitBox");
		iframes=GetNode<Godot.Timer>("Iframes");

		shootTimer.Timeout += OnShootTimerTimeout;
		hitBox.BodyEntered+= OnHitMeteor;
		iframes.Timeout+=OnIframeTimeout;
		
		shootTimer.WaitTime=GameManager.Instance.shootInterval;
		afterburn=0;
		afterburnRatio=0;
		if(GetTree().Paused==true)
		{
			GetTree().Paused=false;
		}
		UpdateDamageVisuals();
		health=maxHealth;
	}
    public override void _Process(double delta)
    {
    }
	public override void _PhysicsProcess(double delta)

	{

		if (Input.IsActionJustPressed("pause"))
		{
			EmitSignal(SignalName.PauseChange);
		}
		if (GameManager.Instance.State != GameState.Playing)
		{
			return;
		}
		Vector2 direction= Vector2.Zero;
		
		if(Input.IsActionPressed("up")){
			direction.Y=-1;
		}
		if(Input.IsActionPressed("down")){
			direction.Y=1;
		}
		if(Input.IsActionPressed("left")){
			direction.X=-1;
		}
		if(Input.IsActionPressed("right")){
			direction.X=1;
		}

		if (direction != Vector2.Zero)
			direction = direction.Normalized();

		Velocity=direction*speed;
		MoveAndSlide();

		if(Input.IsActionPressed("shoot")){
			
			if(shootTimer.IsStopped()) {
			OnShootTimerTimeout();
			shootTimer.Start();
			}

		}
		else shootTimer.Stop();
		shipSpeed=bgSpeed+aftbrnBonus*afterburnRatio;
		GameManager.Instance.shipSpeed = shipSpeed;
		afterburn = Mathf.Max(0, afterburn - afterburnDecreaseRate * (float)delta);
		afterburnRatio=afterburn/maxAfterburn;
		}
	void OnShootTimerTimeout()
	{
		var bullet = (BulletMovement)bulletScene.Instantiate(); 
		bullet.GlobalPosition=marker.GlobalPosition;
		bullet.player=this;
		GetParent().AddChild(bullet);
	}
	void OnHitMeteor(Node2D meteor)
	{
		if (meteor.IsInGroup("meteors"))
		{
			TakeDamage(1);
		}
	}
	public void AddScoreAndAftbrn(int i)
	{
		afterburn=Mathf.Min(maxAfterburn,afterburn+i);
		score+=i;
	}
	void UpdateDamageVisuals()
	{
		if (health==maxHealth)
		{
			damageOverlay.Hide();
		}
		else if (health < maxHealth)
		{
			damageOverlay.Show();
			float ratio=1f-(float)health/maxHealth;
			int frame=(int)(ratio*3);
			damageOverlay.Frame=Mathf.Clamp(frame,0,2);
		}
		
	}
	void TakeDamage(int amount)
	{
		if(invincible) return;
		health-=amount;
		if (health<0)
		{
			health=0;
			EmitSignal(SignalName.PlayerDied,score);
		}
		invincible=true;
		iframes.Start();
		Blink();
		UpdateDamageVisuals();
		EmitSignal(SignalName.HealthChange,health);
	}
	void OnIframeTimeout()
	{
		invincible=false;
		this.Visible=true;
	}
	async void Blink()
	{
		while (invincible&&GameManager.Instance.State==GameState.Playing)
		{
			this.Visible=false;
			await ToSignal(GetTree().CreateTimer(0.1,false,false,true),"timeout");

			this.Visible=true;
			await ToSignal(GetTree().CreateTimer(0.1,false,false,true),"timeout");
		}
		this.Visible=true;
	}
	
}
