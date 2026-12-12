using System.Linq;
using Godot;
using Godot.Collections;
using MagicFarmer.custom_resources;

namespace MagicFarmer.scripts.globals;

[GlobalClass]
[Tool]
public partial class TileMapEditor : Node2D
{
	private Dictionary<string, TileMapRecord> _tileRecords = new();

	public void SetTileRecord(Array<Vector2I> cellsToChange, int terrainSet, int terrain, TileMapLayer layer, string levelUid, string tileMapUid)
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
			
			Record(records, levelUid, tileMapUid);
		}
		catch
		{
			GD.PrintErr("Could not set tile record");
		}
	}

	private void Record(Array<CellRecord> newRecord, string levelUid, string tileMapUid)
	{
		if (!_tileRecords.TryGetValue(levelUid, out TileMapRecord currentLevelsRecords))
		{
			currentLevelsRecords = new TileMapRecord();
			currentLevelsRecords.CellRecords = new Dictionary<string, Array<CellRecord>>
			{
				[tileMapUid] = newRecord
			};
			_tileRecords[levelUid] = currentLevelsRecords;
			return;
		}

		if (!currentLevelsRecords.CellRecords.TryGetValue(tileMapUid, out Array<CellRecord> temp))
		{
			temp = newRecord;
			currentLevelsRecords.CellRecords[tileMapUid] = temp;
			_tileRecords[levelUid] = currentLevelsRecords;
		}
		
		foreach (var record in newRecord)
		{
			if (temp.Any(x => x.Coords.Equals(record.Coords)))
			{
				temp.Remove(temp.First(x => x.Coords.Equals(record.Coords)));
			}
			
			temp.Add(record);
		}
		currentLevelsRecords.CellRecords[tileMapUid] = temp;
		_tileRecords[levelUid] = currentLevelsRecords;
	}

	public void SaveRecord()
	{
		
	}

	public void LoadRecord()
	{
		
	}

	public Error ApplyRecord(string uid, TileMapLayer layer, string tileMapUid)
	{
		if (!_tileRecords.TryGetValue(uid, out TileMapRecord tileMapRecord))
		{
			return Error.DoesNotExist;
		}

		if (!tileMapRecord.CellRecords.TryGetValue(tileMapUid, out Array<CellRecord> records))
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
