using System;
using Godot;
using RPG.scripts.building;
using RPG.scripts.globals;
using RPG.scripts.level_scripts;

namespace MagicFarmer.scripts.building.houses;

[Tool]
public partial class WizardTower : Building
{
	[Export] public LevelTransition EntranceArea;

	private GlobalHandler _global;
	public override void HandleRotation()
	{
		
	}
	
	public override void _Ready()
	{
		base._Ready();
		if (!Engine.IsEditorHint())
		{
			_global = GetNode<GlobalHandler>("/root/GlobalHandler");
		}
	}

	private void _on_Area2D_body_entered(Node2D body)
	{
		
	}

	public override void _EnterTree()
	{
		EntranceArea?.BodyEntered += _on_Area2D_body_entered;
	}

	public override void _ExitTree()
	{
		EntranceArea?.BodyEntered -= _on_Area2D_body_entered;
	}
}
