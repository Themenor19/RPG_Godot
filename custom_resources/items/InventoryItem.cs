using System.IO;
using Godot;
using Godot.Collections;

public enum ItemTypes { Consumable, Weapon, Armor, Spell, Seed, Tool, Coin, Material}
public enum ItemEffects { None, Heal, Damage, Hoes, Cast}
public enum ToolTypes {Default, Hoe, WateringCan, Pickaxe}

[Tool]
[GlobalClass]
public partial class InventoryItem : Resource
{
	private const string ItemsPath = "res://custom_resources/items/";
	
	private int _id;
	
	[Export]
	public int Id
	{
		get => _id;
		set => _id = value;
	}
	[ExportToolButton("Generate Next Id", Icon = "Reload")]
	private Callable GenerateNextId => Callable.From(AssignNextId);
	
	[Export] public int Value;
	[Export] public string Name = "";

	private ItemTypes _type;
	[Export]
	public ItemTypes Type
	{
	   get => _type;
	   set
	   {
		  _type = value;
		  NotifyPropertyListChanged();
	   }
	}

	private ItemEffects _effect;
	[Export]
	public ItemEffects Effect
	{
	   get => _effect;
	   set
	   {
		  _effect = value;
		  NotifyPropertyListChanged();
	   }
	}

	//Either the spell scene or flower scene
	[Export(PropertyHint.File, "*.tscn")] public string ItemUid;
	
	[Export] public Texture2D Icon;
	[Export] public ToolTypes ToolType { get; set; } = ToolTypes.Default;
	[Export] public int HealAmount;
	[Export] public int Damage {get; set;}
	[Export] public string Description { get; set; }

	private PackedScene _itemScene;
	public PackedScene ItemScene
	{
		get
		{
			if (_itemScene == null && !string.IsNullOrEmpty(ItemUid))
			{
				_itemScene = GD.Load<PackedScene>(ItemUid);
			}
			return _itemScene;
		}
		private set => _itemScene = value;
	}

	// 1. Keep the constructor completely empty. No logic runs here during asset loading!
	public InventoryItem()
	{
		if (string.IsNullOrEmpty(ItemUid)) return;
		ItemScene = GD.Load<PackedScene>(ItemUid);
	}

	private void AssignNextId()
	{
		int maxId = FindMaxIdInDirectory(ItemsPath);
		Id = maxId + 1;
		EmitChanged();
	}

	private int FindMaxIdInDirectory(string currentPath)
	{
		using var dir = DirAccess.Open(currentPath);
		if (dir == null)
		{
			GD.PrintErr($"Directory {currentPath} not found.");
			return 0;
		}

		int maxId = 0;
		dir.ListDirBegin();
		string fileName = dir.GetNext();

		while (!string.IsNullOrEmpty(fileName))
		{
			// Ignore special navigation folders and hidden folders (like .godot)
			if (fileName == "." || fileName == ".." || fileName.StartsWith("."))
			{
				fileName = dir.GetNext();
				continue;
			}

			string fullPath = currentPath.PathJoin(fileName);

			if (dir.CurrentIsDir())
			{
				// Recursively scan the subdirectory
				int subDirMaxId = FindMaxIdInDirectory(fullPath);
				if (subDirMaxId > maxId)
				{
					maxId = subDirMaxId;
				}
			}
			else if (fileName.EndsWith(".tres") && fullPath != ResourcePath)
			{
				var res = GD.Load<Resource>(fullPath);
				if (res is InventoryItem item)
				{
					if (item.Id > maxId)
					{
						GD.Print($"Found item {item.Name} ({fullPath}) with Id {item.Id}");
						maxId = item.Id;
					}
				}
				else
				{
					GD.PushWarning($"Skipped '{fullPath}': loaded as {res?.GetType().Name ?? "null"}, not InventoryItem.");
				}
			}

			fileName = dir.GetNext();
		}

		dir.ListDirEnd();
		return maxId;
	}


	public override void _ValidateProperty(Dictionary property)
	{
	   base._ValidateProperty(property);
	   var propertyName = property["name"].AsStringName();
	   
	   if (propertyName == PropertyName.Damage)
	   {
		  if ((Type != ItemTypes.Weapon && Type != ItemTypes.Spell) || Effect != ItemEffects.Damage)
		  {
			 property["usage"] = (int)PropertyUsageFlags.NoEditor;
		  }
	   }
	   
	   if (propertyName == PropertyName.HealAmount)
	   {
		  if (Type is not ItemTypes.Spell and not ItemTypes.Consumable || Effect != ItemEffects.Heal)
		  {
			 property["usage"] = (int)PropertyUsageFlags.NoEditor;
		  }
	   }

	   if (propertyName == PropertyName.ToolType || propertyName == PropertyName.Effect)
	   {
		  if (Type is not ItemTypes.Tool)
		  {
			 property["usage"] = (int)PropertyUsageFlags.NoEditor;
		  }
	   }

	   if (propertyName == PropertyName.ItemUid)
	   {
		  if (Type is not ItemTypes.Spell and not ItemTypes.Seed)
		  {
			 property["usage"] = (int)PropertyUsageFlags.NoEditor;
		  }
	   }
	}
}

public abstract class ItemData
{
	public int Quantity { get; set; }
	public string Name { get; set; }
	public ItemTypes Type { get; set; }
	public ItemEffects Effect { get; set; }
	public Texture2D Texture { get; set; }
	public string ScenePath { get; set; }
}
