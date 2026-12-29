using System.Linq;
using Godot;
using RPG.custom_resources.inventory;
using RPG.scripts.globals;
using Inventory = MagicFarmer.custom_resources.inventory.Inventory;

namespace RPG.scripts.ui;

public partial class InventoryHotbar : Control
{
	public HotbarSlot CurrentSelectedSlot;
	
	public int SlotSelected = -1;
	
	[Export] private HBoxContainer _hotbarContainer;
	private GlobalHandler _global;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		UpdateHotbar(_global.HotbarInventory, _global.PlayerInventory);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void UpdateHotbar(Inventory hotbarInventory, Inventory playerInventory)
	{
		ClearHotbar();
		for (var i = 0; i < hotbarInventory.Items.Count; i++)
		{
			var slot = _global.HotbarSlotScene.Instantiate<HotbarSlot>();
			slot.SetIndex(i);
			var item = hotbarInventory.Items[i];
			if (item == null)
			{
				slot.SetEmpty();
			}
			else
			{
				slot.SetItem(item);
			}
			_hotbarContainer.AddChild(slot);
		}

		SetHotbarSelected(SlotSelected);
	}

	private void ClearHotbar()
	{
		foreach (var item in _hotbarContainer.GetChildren())
		{
			_hotbarContainer.RemoveChild(item);
			item.QueueFree();
		}
	}

	public void CheckHotbarSelected(int slotIndex)
	{
		if (slotIndex < 0 || slotIndex >= _hotbarContainer.GetChildCount() || slotIndex == SlotSelected)
		{
			SetHotbarSelected(-1);
			CurrentSelectedSlot = null;
		}
		else
		{
			var index = SetHotbarSelected(slotIndex);

			if (index == -1)
			{
				CurrentSelectedSlot = null;
				return;
			}
			CurrentSelectedSlot = _hotbarContainer.GetChild<HotbarSlot>(index);
		}
	}
	
	public int SetHotbarSelected(int slotIndex)
	{
		SlotSelected = slotIndex;
		ResetSelectedSlots();
		if (SlotSelected == -1)
		{
			return -1;
		}
		var item = _hotbarContainer.GetChild(slotIndex) as HotbarSlot;
		if (item != null)
		{
			if (!item.SetSelected())
			{
				SlotSelected = -1;
				return -1;
			}
		}
		
		return slotIndex;
	}

	public void ResetSelectedSlots()
	{
		foreach (var item in _hotbarContainer.GetChildren())
		{
			var hotbarSlot = item as HotbarSlot;
			if (hotbarSlot == null) continue;
			hotbarSlot.SetUnselected();
		}
	}

	public int GetSelectedItemIndex()
	{
		return SlotSelected;
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		_global.PlayerInventoryUpdated -= UpdateHotbar;
	}

	public override void _EnterTree()
	{
		base._EnterTree();
		_global = GetTree().GetRoot().GetChildren().OfType<GlobalHandler>().FirstOrDefault();
		_global.PlayerInventoryUpdated += UpdateHotbar;
	}
}
