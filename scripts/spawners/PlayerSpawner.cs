using Godot;

namespace MagicFarmer.scripts.spawners;

[GlobalClass]
public partial class PlayerSpawner : Node2D
{
	[Export] public Sprite2D SpawnerSprite;
	[Export] public Level ParentLevel;

	public virtual Player Spawn(Player player)
	{
		var parent = player.GetParent();
		if (parent == null)
		{
			ParentLevel.AddChild(player);
			player.GlobalPosition = SpawnerSprite.GlobalPosition;
		}
		else
		{
			player.Reparent(ParentLevel);
		  
			Vector2 targetPos = SpawnerSprite.GlobalPosition;
		  
			Callable.From(() => player.GlobalPosition = targetPos).CallDeferred();
		}
	   
		return player;
	}

	public override void _Ready()
	{
		Visible = false;
	}
}
