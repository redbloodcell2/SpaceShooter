using System.Collections;
using Godot;

public partial class BulletMovement : Area2D
{
    public Player player;
    VisibleOnScreenNotifier2D onscreen;
    public float bulletSpeed;
    
    public override void _Ready()
    {
        bulletSpeed=player.bulletSpeed;
        onscreen=GetNode<VisibleOnScreenNotifier2D>("VisibleOnScreenNotifier2D");
        onscreen.ScreenExited += ScreenExited;
        BodyEntered+=OnMeteorHit;
    }
    public override void _PhysicsProcess(double delta)
    {
        if (GameManager.Instance.State != GameState.Playing)
		{
			return;
		}
        Position += new Vector2(0,-1)*bulletSpeed*(float)delta;
    }

    private void ScreenExited()
    {
        QueueFree();
    }
    private void OnMeteorHit(Node2D meteor)
    {
        if (meteor.IsInGroup("meteors"))
        { 
            MeteorMovement meteorx=(MeteorMovement) meteor;
            if (meteorx.isBig)
                meteorx.Hit();
            else meteorx.Explode();
            player.AddScoreAndAftbrn(1);
            QueueFree();
        }
    }
}