using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Godot.Collections;
using MagicFarmer.scripts.globals;
using MagicFarmer.scripts.ui;
using RPG.scripts.globals;
using RPG.scripts.spawners;
using PlayerSpawner = MagicFarmer.scripts.spawners.PlayerSpawner;

namespace MagicFarmer.scripts;

public partial class Level : Node2D
{
	public const string NameKey = "Name";
	private const string PlantsKey = "Plants";
		
	[Export]
	public TileMapLayer PlantLayer { get; set; }
	[Export]
	public TileMapLayer GroundLayer { get; set; }
	[Export] 
	public TileMapLayer ObstacleLayer { get; set; }
	[Export]
	public Array<PlayerSpawner> PlayerSpawners { get; set; }

	[Export] public EnemySpawner[] EnemySpawners;
	[Export] public bool CanPlant { get; set; }
	[Export] public UiLayer UiLayer { get; set; }
	
	[Export] public Map Map { get; set; }
	[Export] public Node2D EntityContainer { get; set; }
	
	private readonly List<Vector2I> _scales = [new(1280, 720),  new(1920, 1080), new(640, 360)]; 
	private readonly List<float> _scaleFactors = [1f, 2f, 3f, 4f];

	private Player _player;
	private GlobalHandler _global;

	private PackedScene _plotSelector;
	private Node2D _plotSelectorNode;
	private bool _isPlanting;
	private Vector2I _plotSelectorCoords;
	public readonly List<Vector2I> PlantedSlots = [];
	
	
	private int _currentIndex;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if (!CheckSpawners())
		{
			GD.PrintErr("Level: CheckSpawners failed");
		}
		

		_plotSelector = GD.Load<PackedScene>("res://scenes/plants/plot_selector.tscn");
		_plotSelectorNode = _plotSelector.Instantiate<Node2D>();
		_plotSelectorNode.Visible = false;
		AddChild(_plotSelectorNode);
		

		ObstacleLayer?.Visible = false;
	}

	public bool AddPlayer(Player player, string spawnerName)
	{
		try
		{
			_global = GetTree().GetRoot().GetChildren().OfType<GlobalHandler>().FirstOrDefault();
			var spawner = PlayerSpawners.FirstOrDefault(s => s.Name == spawnerName);
			if (spawner == null)
			{
				var added = AddPlayer(player, Position);
				if (!added)
					throw new Exception("Player spawner not found and could not add player to level using coordinates");
			}
			else
			{
				_player = spawner.Spawn(player);
				if (_player == null) return false;
				if (_global is { SaveManager.SaveLoaded: true })
				{
					_player.Position = _global.SaveManager.SavedPlayerPosition;
				}

			}

			if (_player == null) return false;
			_player.IsPlanting += PlayerPlanting;
			return true;
		}
		catch (Exception e)
		{
			GD.PrintErr(e);
			return false;
		}
	}

	public bool AddPlayer(Player player, Vector2 position)
	{
		_global = GetTree().GetRoot().GetChildren().OfType<GlobalHandler>().FirstOrDefault();
		if (player.GetParent() == null)
		{
			AddChild(player);
		}
		else
		{
			player.Reparent(this);
		}
		player.GlobalPosition = position;
		_player = player;
		if  (_player == null) return false;
		_player.IsPlanting += PlayerPlanting;
		return true;
	}

	private void PlayerPlanting(bool isPlanting)
	{
		_isPlanting = isPlanting;
		if (_isPlanting)
		{
			_plotSelectorNode.Visible = true;
		}
		else
		{
			if (_plotSelectorNode != null)
			{
				_plotSelectorNode.Visible = false;
			}
		}
		
	}

	private void SpawnEnemiesFromSpawners()
	{
		if (EnemySpawners.Length <= 0) return;
		foreach (var spawner in EnemySpawners)
		{
			spawner.SpawnPreset();
		}
	}

	public bool Plant(InventoryItem item)
	{
		if (!CanPlant)  
		{
			GD.PrintErr("Level: Can't plant item");
			return false;
		}
		if (item == null)
		{
			GD.PrintErr("Level: inventory item is null");
			return false;
		}
		if (item.ItemScene == null)
		{
			GD.PrintErr("Level: Item scene is null");
			return false;
		}

		var tileCoords = _plotSelectorCoords;

		if (PlantedSlots.Contains(tileCoords))
		{
			GD.Print("Level: Spot is occupied");
			return false;
		}
		

		if (GroundLayer.GetUsedCells().Contains(tileCoords))
		{
			return false;
		}
		
		var skullFlowerObject = item.ItemScene.Instantiate<BaseFlower>();
		skullFlowerObject.Init(this, tileCoords);
		skullFlowerObject.GlobalPosition = PlantLayer.MapToLocal(tileCoords);
		PlantLayer.AddChild(skullFlowerObject);
		PlantedSlots.Add(tileCoords);
		return true;
	}

	public bool HoeGround()
	{
		if (!CanPlant)
		{
			GD.Print("Level: Can't plant, so can't hoe");
			return false;
		}
		
		var tileCoords = _plotSelectorCoords;
		Array<Vector2I> cellsToErase = [tileCoords];
		_global.TileMapEditor?.SetTileRecord(cellsToErase, 0, -1, GroundLayer, _global.GetSceneUid(SceneFilePath), GroundLayer.Name);
		return false;
	}
	
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (_plotSelectorNode != null && PlantLayer != null)
		{
			
			Vector2 mouseLocal = GroundLayer.ToLocal(GetGlobalMousePosition());
			_plotSelectorCoords = GroundLayer.LocalToMap(mouseLocal);
			Vector2 snappedWorld = GroundLayer.ToGlobal(PlantLayer.MapToLocal(_plotSelectorCoords));
			_plotSelectorNode.GlobalPosition = snappedWorld;
		}
	}

	private bool CheckSpawners()
	{
		foreach (var item in PlayerSpawners)
		{
			if (item is null)
			{
				return false;
			}
		}

		return true;
	}

	public Dictionary Save()
	{
		Map?.SaveMapData();
		Array<Dictionary> plantsData = new Array<Dictionary>();
		var plants = PlantLayer?.GetChildren() ?? [];
		foreach (var plant in plants)
		{
			if (plant is BaseFlower flower)
			{
				var data = flower.GetSaveData();
				plantsData.Add(data);
			}
		}

		var saveData = new Dictionary
		{
			{ NameKey, Name },
			{ PlantsKey, plantsData }
		};
		
		return saveData;
	}

	public Error LoadFromSave(Dictionary saveData)
	{
		try
		{
			var nodesToDelete = Map?.SaverNodes.ToList();
			bool deleteNodes = Map?.LoadMapData() ?? false;

			if (!deleteNodes)
			{
				LoadObjectsFromTileMapLayer(ObstacleLayer);
			}

			if (deleteNodes && nodesToDelete != null)
			{
				foreach (var node in nodesToDelete)
				{
					node.GetParent()?.QueueFree();
				}
			}

			var recordError = _global.TileMapEditor?.ApplyRecord(_global.GetSceneUid(SceneFilePath), GroundLayer, GroundLayer.Name);
			if (recordError != Error.Ok)
			{
				GD.PrintErr($"Error in applying record in level {Name}: {recordError}");
			}
			
			var plantsData = (Array<Dictionary>)saveData[PlantsKey];
			var children = PlantLayer?.GetChildren() ?? [];
			foreach (var plant in children)
			{
				plant.QueueFree();
			}
			
			PlantedSlots.Clear();
			
			foreach (var plantData in plantsData)
			{
				var uid = (string)plantData[BaseFlower.UidKey];
				var plantScene = GD.Load<PackedScene>(uid);
				var plantObject = plantScene.Instantiate<BaseFlower>();
				var error = plantObject.InitFromSave(this, plantData);
				if (error is { Error: Error.Ok })
				{
					if (PlantLayer != null)
					{
						plantObject.GlobalPosition = PlantLayer.MapToLocal(error.PlantedCoordinates);
						PlantLayer.AddChild(plantObject);
						PlantedSlots.Add(error.PlantedCoordinates);
					}
				}
				else
				{
					throw new Exception();
				}
			}
			
			return Error.Ok;
		}
		catch
		{
			return Error.ParseError;
		}
	}

	public void Init()
	{
		LoadObjectsFromTileMapLayer(ObstacleLayer);
		SpawnEnemiesFromSpawners();
	}

	private void LoadObjectsFromTileMapLayer(TileMapLayer tileMapLayer)
	{
		if (tileMapLayer == null) return;
		
		List<String> uidsToLoad = [];
		List<TilemapObject> objects = [];
		var usedTiles = tileMapLayer.GetUsedCells();
		foreach (var usedTile in usedTiles)
		{
			var tile = tileMapLayer.GetCellTileData(usedTile);
			if (tile != null)
			{
				try
				{
					string uid = tile.GetCustomData("uid").AsString();
					if (!uidsToLoad.Contains(uid) && uid != "")
					{
						uidsToLoad.Add(uid);
					}

					var newTileMapObject = new TilemapObject()
					{
						Uid = uid,
						Position = usedTile
					};
					objects.Add(newTileMapObject);
				}
				catch
				{
					GD.PrintErr("Couldn't load tile " + tile);
				}
			}
		}

		foreach (var uid in uidsToLoad)
		{
			var scene = GD.Load<PackedScene>(uid);
			var objectWithUid = objects.Where(o => o.Uid == uid).ToList();
			if (objectWithUid.Count == 0) continue;
			foreach (var obj in objectWithUid)
			{
				var temp = scene.Instantiate<Node2D>();
				if (EntityContainer == null) AddChild(temp);
				else EntityContainer.AddChild(temp);
				var localCoords = ObstacleLayer.MapToLocal(obj.Position);
				temp.GlobalPosition = ObstacleLayer.ToGlobal(localCoords);
			}
		}
	}

	public override void _EnterTree()
	{
		base._EnterTree();
		_global = GetTree().GetRoot().GetChildren().OfType<GlobalHandler>().FirstOrDefault();
		
		if (_global != null)
		{
			_global.CurrentLevel = this;
			_global.CurrentLevelUid = _global.GetSceneUid(SceneFilePath);
		}
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		if (_player != null)
		{
			_player.IsPlanting -= PlayerPlanting;
		}
	
		if (_plotSelectorNode != null && IsInstanceValid(_plotSelectorNode))
		{ ;
			_plotSelectorNode.QueueFree();
			_plotSelectorNode = null;
		}
	}
}

public class TilemapObject
{
	public string Uid { get; set; }
	public Vector2I Position { get; set; }
}
