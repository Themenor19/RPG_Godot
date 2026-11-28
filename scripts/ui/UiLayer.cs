using System.Collections.Generic;
using Godot;

namespace MagicFarmer.scripts.ui;

[GlobalClass]
public partial class UiLayer : CanvasLayer
{
	public override void _Ready()
	{
		
	}
	private List<UiLayerItem> _elements = [];
	public void RegisterArea(Node parent, Node child)
	{
		var item = new UiLayerItem
		{
			ParentNode = parent,
			ChildNode = child,
		};
		
		_elements.Add(item);
		
		child.CallDeferred("reparent", this);
	}

	public void UnregisterArea(Node parent, Node child)
	{
		var item = _elements.Find(x => x.ChildNode == child);
		_elements.Remove(item);
		item.ChildNode.CallDeferred("reparent", item.ParentNode);
	}
}

public class UiLayerItem
{
	public Node ParentNode { get; set; }
	public Node ChildNode { get; set; }
}
