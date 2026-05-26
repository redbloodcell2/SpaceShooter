using System;
using Godot;
using System.Threading;
public partial class MeteorSpawnTimer : Godot.Timer
{
    PackedScene[] mediumRocks;
    PackedScene[] bigRocks;    
    public override void _Ready()
    {
        Timeout+=OnTimeout;
        mediumRocks=new PackedScene[3];
		for (int i = 1; i < 3; i++)
		{
			mediumRocks[i] = GD.Load<PackedScene>($"res://Scenes/Meteors/Brown/MediumBrown{i}.tscn");
		}
        bigRocks=new PackedScene[5];
		for (int i = 1; i < 5; i++)
		{
			bigRocks[i] = GD.Load<PackedScene>($"res://Scenes/Meteors/Brown/BigBrown{i}.tscn");
		}
    }
    public override void _Process(double delta)
    {
        WaitTime=Mathf.Max(0.01,1f/GameManager.Instance.difficulty);
    }
    private void OnTimeout()
    {
        float roll=GD.Randf();
        if (roll <= 0.1)
        {
            SpawnMediumBrown(1);
        }
        else if (roll <= 0.2)
        {
            SpawnMediumBrown(2);
        }
        else if (roll <= 0.4)
        {
            SpawnBigBrown(1);
        }
        else if (roll <= 0.6)
        {
            SpawnBigBrown(2);
        }
        else if (roll <= 0.8)
        {
            SpawnBigBrown(3);
        }
        else
        {
            SpawnBigBrown(4);
        }

    }
    void SpawnMediumBrown(int i)
    {
        MeteorMovement meteor = (MeteorMovement)mediumRocks[i].Instantiate();
        meteor.Init(false);
        meteor.AddToGroup("meteors");
        GetTree().CurrentScene.AddChild(meteor);
    }
    void SpawnBigBrown(int i)
    {
        MeteorMovement meteor = (MeteorMovement)bigRocks[i].Instantiate();
        meteor.Init(true);
        meteor.AddToGroup("meteors");
        GetTree().CurrentScene.AddChild(meteor);
    }
}