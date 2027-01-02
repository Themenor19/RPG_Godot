using System.Linq;
using Godot;
using Godot.Collections;
using MagicFarmer.scripts.helper_classes.save_data;
using RPG.scripts.globals;

namespace MagicFarmer.scripts.globals;

[GlobalClass]
public partial class Map : Node2D
{
	private const string MapSavesFolderBase = $"map_saves/";
	private string _savePath;
	private string MapSavesFolder => $"{_savePath}/{MapSavesFolderBase}";
	
	private GlobalHandler _global;
	public enum MapIds
	{
		None = 0,
		TestLevel1 = 1,
		TestLevel2 = 2,
		TestLevel3 = 3,
		DungeonTest1 = 4,
		DungeonMain1 = 5,
		DungeonMain2 = 6
	}
	
	[Export] public MapIds MapId = MapIds.None;
	public Array<SaverNode> SaverNodes = [];
	public override void _Ready()
	{
		_global = GetTree().GetRoot().GetChildren().OfType<GlobalHandler>().FirstOrDefault();
		_savePath = _global.SaveManager.SavePath;
		DirAccess.MakeDirAbsolute(MapSavesFolder);
	}

	public string GetMapSaveFilePath()
	{
		return $"{MapSavesFolder}map_save_{MapId}.res";
	}
	
	public void RegisterSaverNode(SaverNode saverNode)
	{
		GD.Print($"Register SaverNode {saverNode}");
		SaverNodes.Add(saverNode);
	}

	public void UnregisterSaverNode(SaverNode saverNode)
	{
		GD.Print($"Unregister SaverNode {saverNode}");
		SaverNodes.Remove(saverNode);
	}
	
	public void SaveMapData()
	{
		var newSave = new MapSaveData();
		Array<Dictionary> objects = [];
		foreach (var saverNode in SaverNodes)
		{
				MapObject temp = new MapObject();
				var uid =  ResourceUid.IdToText(ResourceLoader.GetResourceUid(saverNode.GetParent()?.SceneFilePath));
				temp.Uid = uid;
				temp.Data = saverNode.GetSaveDict();
				objects.Add(temp.GetSaveDict());
		}

		newSave.Map = new Dictionary
		{
			[MapId.ToString()] = objects
		};
		
		newSave.Save(GetMapSaveFilePath());
	}

	public bool LoadMapData()
	{
		if (!FileAccess.FileExists(GetMapSaveFilePath()))
		{
			return false;
		}

		var loadedSave = new MapSaveData();
		loadedSave.Load(GetMapSaveFilePath());
		var objects = (Array<Dictionary>)loadedSave.Map[MapId.ToString()];
		foreach (var data in objects)
		{
			Node entity = null;
			try
			{
				var item = new MapObject();
				item.FromSave(data);
				var objectScene = GD.Load<PackedScene>(item.Uid);
				entity = objectScene.Instantiate();
				var saverNode = entity.GetChildren().OfType<SaverNode>().FirstOrDefault();
				GetParent().AddChild(entity);
				saverNode?.ApplySaveDict(item.Data);
			}
			catch
			{
				GD.PrintErr("Could not load save data for " + data);
				entity?.QueueFree();
			}
		}
		return true;
	}
}
