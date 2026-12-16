using System.Linq;
using Godot;
using Godot.Collections;
using MagicFarmer.custom_resources;
using MagicFarmer.scripts.helper_classes.save_data;
using RPG.scripts.globals;

namespace MagicFarmer.scripts.globals;

[GlobalClass]
[Tool]
public partial class TileMapEditor : Node2D
{
	public Dictionary<string, Dictionary<string, Array<CellRecord>>> TileRecords = new();
	private GlobalHandler _global;

	public override void _Ready()
	{
		_global = GetNode<GlobalHandler>("/root/GlobalHandler");
	}
	
	public void SetTileRecord(Array<Vector2I> cellsToChange, int terrainSet, int terrain, TileMapLayer layer, string levelUid, string tileMapName)
	{
		try
		{
			layer.SetCellsTerrainConnect(cellsToChange, terrainSet, terrain);
			Array<CellRecord> records = [];

			foreach (var cell in cellsToChange)
			{
				CellRecord temp = new CellRecord
				{
					Coords = cell,
					TerrainSet = terrainSet,
					Terrain = terrain
				};
				records.Add(temp);
			}
			
			Record(records, levelUid, tileMapName);
		}
		catch
		{
			GD.PrintErr("Could not set tile record");
		}
	}

	private void Record(Array<CellRecord> newRecord, string levelUid, string tileMapName)
	{
		if (!TileRecords.TryGetValue(levelUid, out Dictionary<string, Array<CellRecord>> currentLevelsRecords))
		{
			currentLevelsRecords = new Dictionary<string, Array<CellRecord>>
			{
				[tileMapName] = newRecord
			};
			TileRecords[levelUid] = currentLevelsRecords;
			return;
		}

		if (!currentLevelsRecords.TryGetValue(tileMapName, out Array<CellRecord> temp))
		{
			temp = newRecord;
			currentLevelsRecords[tileMapName] = temp;
			TileRecords[levelUid] = currentLevelsRecords;
		}
		
		foreach (var record in newRecord)
		{
			if (temp.Any(x => x.Coords.Equals(record.Coords)))
			{
				temp.Remove(temp.First(x => x.Coords.Equals(record.Coords)));
			}
			
			temp.Add(record);
		}
		currentLevelsRecords[tileMapName] = temp;
		TileRecords[levelUid] = currentLevelsRecords;
	}
	
	public Error ApplyRecord(string uid, TileMapLayer layer, string tileMapName)
	{
		if (!TileRecords.TryGetValue(uid, out Dictionary<string, Array<CellRecord>> tileMapRecord))
		{
			return Error.DoesNotExist;
		}

		if (!tileMapRecord.TryGetValue(tileMapName, out Array<CellRecord> records))
		{
			return Error.DoesNotExist;
		}

		var batches = new System.Collections.Generic.Dictionary<(int TerrainSet, int Terrain), Array<Vector2I>>();

		foreach (var cell in records)
		{
			var key = (cell.TerrainSet, cell.Terrain);
			if (!batches.TryGetValue(key, out var coords))
			{
				coords = [];
				batches[key] = coords;
			}

			coords.Add(cell.Coords);
		}

		foreach (var ((terrainSet, terrain), coords) in batches)
		{
			layer.SetCellsTerrainConnect(coords, terrainSet, terrain);
		}

		return Error.Ok;
	}

}
