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
	const float speed=750.0f;
	public bool invincible=false;
	public int score=0;
	int maxHealth=4;
	int health=4;
	public float afterburn=0f;
    float maxAfterburn=100f;
	float aftbrnBonus=500f;
	float afterburnDecreaseRate=0.5f;
	public float shipSpeed=300f;
	float baseSpeed=300f;
	public float afterburnRatio=0;
	[Signal] public delegate void PlayerDiedEventHandler(int scr);
	[Signal] public delegate void HealthChangeEventHandler(int health);
	[Signal] public delegate void PauseChangeEventHandler();

	public override void _Ready()
	{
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
		afterburn=0;
		afterburnRatio=0;
		if(GetTree().Paused==true)
		{
			GetTree().Paused=false;
		}
		UpdateDamageVisuals();

	}

    // Called every frame. 'delta' is the elapsed time since the previous frame.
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
		shipSpeed=baseSpeed+aftbrnBonus*afterburnRatio;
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
		if (health==4)
		{
			damageOverlay.Hide();
		}
		else if (health < 4)
		{
			damageOverlay.Show();
			if(health<0) damageOverlay.Frame=0;
			else damageOverlay.Frame=health-1;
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
