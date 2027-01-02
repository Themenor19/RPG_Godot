using Godot;

namespace MagicFarmer.scripts.components.item;

[Tool]
public partial class MagicifyItem : Node2D
{
	private Node2D _item;
	private Color _magicifyColor;

	[Export]
	public Node2D Item
	{
		get => _item;
		set
		{
			_item = value;
			Magicify();
		}
	}

	[Export]
	public Color MagicifyColor
	{
		get => _magicifyColor;
		set
		{
			_magicifyColor = value;
			Magicify();
		}
	}

	

private void Magicify()
	{
		if (Item == null) return;

		var color = MagicifyColor;
		Item.Modulate = color;
	}
}
