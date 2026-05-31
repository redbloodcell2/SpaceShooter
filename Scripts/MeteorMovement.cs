using System.Runtime.CompilerServices;
using Godot;

public partial class MeteorMovement : RigidBody2D
{
    VisibleOnScreenNotifier2D onscreen;
    bool hasenteredscreen= false;
    float meteorSpeed;
    float spawn=GD.RandRange(20,1900);
    public bool isBig=false;
    public int health=3;
    bool destroyed = false;

    public override void _Ready()
    {
        

        AngularVelocity = GD.RandRange(-3, 3);

        onscreen=GetNode<VisibleOnScreenNotifier2D>("VisibleOnScreenNotifier2D");
        onscreen.ScreenExited += ScreenExited;
        onscreen.ScreenEntered+= ScreenEntered;
        GlobalPosition=new Vector2(spawn,-50);
    }
    public void Init(bool big)
    {
        meteorSpeed=GameManager.Instance.shipSpeed;
        isBig=big;
        float speed = isBig ? meteorSpeed * 0.8f : meteorSpeed * 1.2f;
        speed = Mathf.Min(speed, isBig ? 1200f : 1600f);
        LinearVelocity = new Vector2(
            GD.RandRange(-200,200),
            speed
        );
    }
    public override void _PhysicsProcess(double delta)
    {
    }

    private void ScreenExited()
    {
        if(hasenteredscreen)
        QueueFree();
    }
    private void ScreenEntered()
    {
        hasenteredscreen= true;
    }

    public void Hit()
    {
        health--;
        if (health <= 0)
        {
            Explode();
        }
        else
        {
            FlashWhite();
        }
    }
    async void FlashWhite()
    {
        var sprite=GetNode<Sprite2D>("Sprite2D");
        sprite.Modulate=new Color(2,2,2,2);
        await ToSignal(GetTree().CreateTimer(0.1f),"timeout");
        sprite.Modulate= new Color(1,1,1,1);
    }
    public void Explode()
    {
        if(destroyed) return;
        destroyed=true;
        Vector2 baseDir = LinearVelocity.Normalized();
        Vector2 perp = baseDir.Rotated(Mathf.Pi / 2);
        LinearVelocity=Vector2.Zero;
        AngularVelocity=0;

        GetNode<CollisionPolygon2D>("CollisionPolygon2D")
        .SetDeferred("disabled", true);

        GetNode<Sprite2D>("Sprite2D").Hide();

        var explosion=GetNode<AnimatedSprite2D>("Explosion");
        explosion.Show();
        explosion.Play("explosion");
        if (isBig)
        {
            for(int i=0;i<2;i++){
                PackedScene mediumRock = GD.Load<PackedScene>($"res://Scenes/Meteors/Brown/MediumBrown{GD.RandRange(1,2)}.tscn");
                var medium = (MeteorMovement)mediumRock.Instantiate();
                medium.Init(false);
                Vector2 initVel=medium.LinearVelocity;
                medium.AddToGroup("meteors");
                GetParent().CallDeferred("add_child",medium);
                medium.SetDeferred("global_position", GlobalPosition + (i == 0 ? perp : -perp) * 20f);
                medium.SetDeferred("linear_velocity",initVel+(i == 0 ? perp : -perp) * 150f);
            }
        }
        explosion.AnimationFinished+=() => QueueFree();
    }
}