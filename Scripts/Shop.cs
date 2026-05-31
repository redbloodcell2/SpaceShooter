using Godot;
using System;
using System.Numerics;

public partial class Shop : Control
{
	int[] buttonPressed;
	int[] maxButtonPress;
	MenuButton[] upgrades=new MenuButton[5];
	MenuButton okay;
	public override void _Ready()
	{
		buttonPressed=GameManager.Instance.buttonPressed;
		maxButtonPress=GameManager.Instance.maxButtonPress;

		ProcessMode = Node.ProcessModeEnum.Always;
		upgrades[0]=GetNode<MenuButton>("Maneuver");
		upgrades[1]=GetNode<MenuButton>("Gun");
		upgrades[2]=GetNode<MenuButton>("Health");
		upgrades[3]=GetNode<MenuButton>("AftbrnMax");
		upgrades[4]=GetNode<MenuButton>("AftbrnRateEff");
		okay=GetNode<MenuButton>("Okay");

		for(int i = 0; i < upgrades.Length; i++)
		{
			if (buttonPressed[i] >= maxButtonPress[i])
					upgrades[i].Disabled = true;
		}

		upgrades[0].Pressed+= OnManeuver;
		upgrades[1].Pressed+= OnGun;
		upgrades[2].Pressed+= OnHealth;
		upgrades[3].Pressed+= OnAftbrnMax;
		upgrades[4].Pressed+= OnAftbrnRateEff;
		okay.Pressed += OnContinue;
	}
	public override void _Process(double delta)
	{
	}

	private void OnManeuver()
	{
		if(TryUpgrade(0)) GameManager.Instance.UpgradeManeuver();
	}
	private void OnGun()
	{
		if(TryUpgrade(1)) GameManager.Instance.UpgradeGun();
	}
	private void OnHealth()
	{
		if(TryUpgrade(2)) GameManager.Instance.UpgradeHealth();
	}
	private void OnAftbrnMax()
	{
		if(TryUpgrade(3)) GameManager.Instance.UpgradeAftbrnMax();
	}
	private void OnAftbrnRateEff()
	{
		if(TryUpgrade(4)) GameManager.Instance.UpgradeAftbrnRateEff();
	}
	private bool TryUpgrade(int index)
	{
		if (buttonPressed[index] >= maxButtonPress[index]) return false;
		buttonPressed[index]++;
		if (buttonPressed[index] >= maxButtonPress[index])
			upgrades[index].Disabled = true;
		return true;
	}	

	private void OnContinue()
	{
		GetTree().ChangeSceneToFile("res://Scenes/Title.tscn");
	}
}
