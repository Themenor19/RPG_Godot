using Godot;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Godot.Collections;
using MagicFarmer.scripts;
using MagicFarmer.scripts.helper_classes.save_data;
using RPG.scripts.globals;
using RPG.scripts.helper_classes;
using RPG.scripts.helper_classes.save_data;

public partial class SaveManager : Node2D
{
	private GlobalHandler _global;

	private string _saveName = string.Empty;
	public string SaveName
	{
		get
		{
			if (_saveName == string.Empty)
			{
				_saveName = GenerateSaveName();
			}
			return _saveName;
		}
		set => _saveName = value;
	}
	public const string BaseSavePath = "user://saves";

	public string SavePath => $"{BaseSavePath}/{SaveName}";
	private string PlayerSavePath => $"{SavePath}/playerData.save";
	private string LevelsSavePath => $"{SavePath}/levelsData.save";
	private string TileMapSavePath => $"{SavePath}/tileMapData.save";

	

	public const string LevelNameKey = "LevelName";
	private const string LevelKey = "Level";
	public Array<Dictionary> SavedLevels = [];

	public float StartingTime = -1f;
	
	public bool SaveLoaded;
	public Vector2 SavedPlayerPosition;

	private readonly SemaphoreSlim _saveLock = new(1, 1);

	public string[] GetSaves()
	{
		string[] saveNames = DirAccess.GetDirectoriesAt(BaseSavePath);
		foreach (string saveName in saveNames)
		{
			string fullPath = $"{BaseSavePath.TrimEnd('/')}/{saveName}";
			GD.Print($"Folder Name: {saveName} | Full Path: {fullPath}");
		}
		return saveNames;
	}

	public void NewSave(bool saveGameUponLoad = true)
	{
		SaveName = "";
		SavedLevels = [];
		StartingTime = -1f;
		SaveLoaded = false;
		SavedPlayerPosition = new Vector2();
		_global.ResetSave();
		if (saveGameUponLoad)
		{
			_global.PlayerSpawned += SaveNewGame;
		}
	}

	private void SaveNewGame(Vector2 position)
	{
		_global.PlayerSpawned -= SaveNewGame;
		_ = BinarySaveAsync(position);
	}

	private string GenerateSaveName()
	{
		var saves = GetSaves();

		try
		{
			var regex = new Regex(@"save_\s*(\d+)");

			int? highestNumber = saves
				.Select(save => regex.Match(save))
				.Where(match => match.Success)
				.Select(match => int.Parse(match.Groups[1].Value))
				.DefaultIfEmpty()
				.Max();

			return $"save_{highestNumber + 1}";
		}
		catch
		{
			return $"save_1";
		}
	}
	
	//Saves the Player Data using Godot's Binary system instead of JSON
	public async Task<bool> BinarySaveAsync(Vector2 position)
	{
		// Skip or wait if a save is already in progress
		if (!await _saveLock.WaitAsync(0))
		{
			GD.PushWarning("Save already in progress. Skipping duplicate save request.");
			return false;
		}

		try
		{
			if (SaveName == "") return false;
			// 1. MAIN THREAD: Gather all SceneTree & node data safely
			PlayerSaveData playerSaveData = new()
			{
				PlayerPosition = position,
				CurrentGold = _global.CoinAmount,
				Inventory = _global.PlayerInventory.Items
					.Where(i => i != null)
					.Select(i => new InventoryItemSaveData
					{
						ItemId = i.Item.Id,
						Quantity = i.Quantity,
						Index = _global.PlayerInventory.Items.IndexOf(i)
					})
					.ToList(),
				CurrentHealth = _global.PlayerNode.HealthPool.GetCurrentHealth(),
				MaxHealth = _global.PlayerNode.HealthPool.GetBaseHealth(),
				StartingTime = _global.DayNightCycle.GetCurrentTime(),
			};
			
			SaveLevel(_global.CurrentLevel);
			
			LevelSaveData levelSave = new()
			{
				// Duplicate(true) creates a deep copy so gameplay changes won't mutate data mid-write
				Levels = SavedLevels.Duplicate(true),
				CurrentLvl = _global.CurrentLevelUid ?? ""
			};
			
			TileMapSaveData tileMapSaveData = new TileMapSaveData();
			tileMapSaveData.Records = _global.TileMapEditor.TileRecords;
			

			// Capture paths locally in case SaveName changes during the background write
			string playerPath = PlayerSavePath;
			string levelsPath = LevelsSavePath;
			string tileMapPath = TileMapSavePath;

			// 2. BACKGROUND THREAD: Offload binary serialization and disk I/O
			return await Task.Run(() =>
			{
				bool playerSaved = playerSaveData.Save(playerPath);
				bool levelsSaved = levelSave.Save(levelsPath);
				bool tileMapSaved = tileMapSaveData.Save(tileMapPath);
				return playerSaved && levelsSaved && tileMapSaved;
			});
		}
		finally
		{
			_saveLock.Release();
		}
	}
	
		public void SaveLevel(Level level)
	{
		var saveData = level.Save();
		var levelSave = new Dictionary
		{
			{ LevelNameKey, level.Name },
			{ LevelKey, saveData }
		};
		if (SavedLevels.Count > 0 &&
			SavedLevels.Any(s => s[LevelNameKey].AsString() == levelSave[LevelNameKey].AsString()))
		{
			SavedLevels.Remove(SavedLevels.First(s =>
				s[LevelNameKey].AsString() == levelSave[LevelNameKey].AsString()));
		}

		SavedLevels.Add(levelSave);
	}

	//Loads the Player Data using Godot's Binary system instead of JSON
	public bool BinaryLoadSave(string savePath = null)
	{
		try
		{
			PlayerSaveData playerSave = new();

			bool saveLoaded = playerSave.Load(savePath ?? PlayerSavePath);
			if (!saveLoaded) throw new Exception("Failed to Load save");
			
			SavedPlayerPosition = playerSave.PlayerPosition;
			_global.CoinAmount = playerSave.CurrentGold;
			_global.PlayerNode ??= _global._playerNodeReference.Instantiate<Player>();
			if (_global.PlayerNode.GetParent() != this)
			{
				_global.PlayerNode.GetParent()?.RemoveChild(_global.PlayerNode);
				_global.AddChild(_global.PlayerNode);
			}
			_global.PlayerNode.Visible = false;
			_global.PlayerNode.HealthPool.SetHealthBar(playerSave.CurrentHealth, playerSave.MaxHealth);
			//clear inventory
			for (int i = 0; i < _global.PlayerInventory.Items.Count; i++)
			{
				_global.PlayerInventory.Items[i] = null;
			}

			_global.RebuildInventory(playerSave.Inventory);
			

			StartingTime = Math.Abs(playerSave.StartingTime - (-1f)) < .001 ? -1 : playerSave.StartingTime;

			
			TileMapSaveData tileMapSaveData = new TileMapSaveData();
			
			saveLoaded = tileMapSaveData.Load(TileMapSavePath);
			if (!saveLoaded)
			{
				GD.PrintErr("Failed to TileMap");
			}
			else
			{
				_global.TileMapEditor.TileRecords = tileMapSaveData.Records;
			}
			
			LevelSaveData levelSave = new();
			saveLoaded = levelSave.Load(LevelsSavePath);

			if (!saveLoaded)
			{
				GD.PrintErr("Failed to Load Levels");
				_global.CurrentLevelUid = _global.FallbackStartingScene;
			}
			else
			{
				SavedLevels = levelSave.Levels;
				_global.CurrentLevelUid = levelSave.CurrentLvl;
			}
			

			_global.DayNightCycle.Init();


			SaveLoaded = true;
			return true;
		}
		catch (Exception e)
		{
			GD.PrintErr(e.Message);

			SaveLoaded = false;
			return false;
		}
	}

	public Error LoadLevelSave(Level level)
	{
		try
		{
			if (SavedLevels.Count <= 0) return Error.DoesNotExist;
			var save = SavedLevels.First(s => s[LevelNameKey].AsString() == level.Name);
			var error = level.LoadFromSave((Dictionary)save[LevelKey]);
			return error;
		}
		catch
		{
			return Error.DoesNotExist;
		}
	}

	public override void _EnterTree()
	{
		base._EnterTree();
		_global = GetTree().GetRoot().GetChildren().OfType<GlobalHandler>().FirstOrDefault();
	}
	
}
