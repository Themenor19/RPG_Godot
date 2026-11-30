using System.Linq;
using Godot;
using RPG.custom_resources.inventory;
using RPG.scripts.globals;

namespace RPG.scripts.ui;

[Tool]
[GlobalClass]
public partial class WorldInventoryItem : Node2D
{
	private GlobalHandler _global;
	
	private InventoryItem _itemResource;
	[Export]
	public InventoryItem ItemResource
	{
		get => _itemResource;
		set
		{
			_itemResource = value;
			UpdateVisuals();

			if (value == null || string.IsNullOrEmpty(value.ResourcePath)) return;

			long id = ResourceLoader.GetResourceUid(value.ResourcePath);
			if (id != ResourceUid.InvalidId)
			{
				_itemUid = ResourceUid.IdToText(id);
			}
		}
	}

	private string _itemUid;
	[Export]
	public string ItemUid
	{
		get => _itemUid;
		set
		{
			_itemUid = value;
			if (string.IsNullOrEmpty(value)) return;   // don't clear a resource that was already set

			var itemResource = GD.Load<InventoryItem>(value);
			if (itemResource != null) ItemResource = itemResource;
		}
	}
	
	private int _itemResourceQuantity;

	[Export]
	public int ItemResourceQuantity
	{
		get => _itemResourceQuantity;
		set { _itemResourceQuantity = value; UpdateVisuals(); }
	}
	
	private Sprite2D _sprite;
	[Export]
	public Sprite2D Sprite
	{
		get => _sprite;
		set { _sprite = value; UpdateVisuals(); }
	}

	private Label _quantityLabel;
	[Export]
	public Label QuantityLabel
	{
		get => _quantityLabel;
		set { _quantityLabel = value; UpdateVisuals(); }
	}

	private void UpdateVisuals()
	{
		if (_sprite != null)
			_sprite.Texture = _itemResource?.Icon;

		if (_quantityLabel != null)
		{
			_quantityLabel.Text = _itemResourceQuantity.ToString();
			_quantityLabel.Visible = _itemResourceQuantity > 1;
		}
	}
	[Export] private float _scale = .5f;
	



	public override void _Ready()
	{
		_global = GetTree().GetRoot().GetChildren().OfType<GlobalHandler>().FirstOrDefault();
		Scale = Vector2.One * _scale;
	}

	public override void _Process(double delta)
	{
		if (Sprite == null || ItemResource == null) return;

		Position = Position.Round();
		GlobalPosition = GlobalPosition.Round();
	}

	private void _on_area_2d_body_entered(Node2D body)
	{
		if (body is MagicFarmer.scripts.Player)
		{
			var inventoryItem = new InventoryItemSlot
			{
				Item = ItemResource,
				Quantity = ItemResourceQuantity
			};
			
			if (_global.AddItemToPlayer(inventoryItem, InventoryToAdd.Inventory))
			{
				QueueFree();
			}
		}
	}
	
}
