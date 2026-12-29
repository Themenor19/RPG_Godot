using Godot;
using Godot.Collections;
using RPG.custom_resources.inventory;

namespace MagicFarmer.custom_resources.inventory;

[GlobalClass]
[Tool]
public partial class Inventory : Resource
{
	[Export]
	public Array<InventoryItemSlot> Items { get; set; } = new();
}
