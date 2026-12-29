using System.Linq;
using Godot;
using MagicFarmer.custom_resources.inventory; 
using RPG.scripts.globals;
using RPG.scripts.ui;


namespace MagicFarmer.scripts.components.building;

[Tool]
[GlobalClass]
public partial class Breakable: Area2D
{
	[Export] public Inventory Drops;
	[Export] public Node2D NodeToBreak;
	
	private uint _minDrops = 1;
	private uint _maxDrops = 5;

	[Export]
	public uint MinDrops
	{
		get => _minDrops;
		set
		{
			_minDrops = value;
			if (_minDrops > _maxDrops) _minDrops = _maxDrops;
		}
	}

	[Export]
	public uint MaxDrops
	{
		get => _maxDrops;
		set
		{
			_maxDrops = value;
			if (_maxDrops < _minDrops) _maxDrops = _minDrops;
		}
	}

	private GlobalHandler _global;
	private PackedScene _worldObject;

	public override void _Ready()
	{
		_global = GetTree().GetRoot().GetChildren().OfType<GlobalHandler>().FirstOrDefault();
		_worldObject = _global?.WorldInventoryItemScene;
	}
	
public void Break()
{
	Vector2 spawnOrigin = GlobalPosition; // Cache before NodeToBreak is queued for deletion

	if (Drops != null && Drops.Items.Count > 0 && _worldObject != null)
	{
		uint numItemsToSpawn = 1;
		int randomIndex = GD.RandRange(0, Drops.Items.Count - 1);
		var drop = Drops.Items[randomIndex];

		if (drop.Item.Name == "Gold Coin")
		{
			numItemsToSpawn = (GD.Randi() % MaxDrops) + 1;
			if (numItemsToSpawn < MinDrops) numItemsToSpawn = MinDrops;
		}

		for (int i = 0; i < numItemsToSpawn; i++)
		{
			Vector2 offset = new Vector2(GD.RandRange(-5, 5) * 2, GD.RandRange(-5, 5) * 2);
			CallDeferred(MethodName.SpawnDrop, drop.Item, spawnOrigin + offset);
		}
	}

	NodeToBreak?.QueueFree();
}

private void SpawnDrop(Resource itemResource, Vector2 targetGlobalPos)
{
	var container = _global.CurrentLevel.EntityContainer;
	var tempObject = _worldObject.Instantiate<WorldInventoryItem>();
	tempObject.ItemResource = itemResource as InventoryItem;
	container.AddChild(tempObject);
	tempObject.GlobalPosition = targetGlobalPos;
	tempObject.ResetPhysicsInterpolation();
}


	
}
