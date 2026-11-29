using Godot;
using System;
using System.Linq;
using Godot.Collections;
using Microsoft.VisualBasic;


[Tool]
public partial class SaverNode : Node2D
{
	public const string SaverNodeGroup = "saver_node";

	[Export] public Array<string> PropertiesToSave = [];
	private Array<string> _suggestedProperties = [];

	public override void _Ready()
	{
		AddToGroup(SaverNodeGroup);
		if (Engine.IsEditorHint())
		{
			UpdatePropertyList();
		}
	}

	private void UpdatePropertyList()
	{
		var parent = GetParent();
		if (parent == null) return;
		
		_suggestedProperties.Clear();
		var allProps = parent.GetPropertyList();
		foreach (var p in allProps)
		{
			var pName = p["name"].ToString();
			_suggestedProperties.Add(pName);
		}
		
		NotifyPropertyListChanged();
	}
	
	public override void _ValidateProperty(Dictionary property)
	{
		GD.Print("validating property");
		base._ValidateProperty(property);
		var propertyName = property["name"].AsStringName();

		if (propertyName == PropertyName.PropertiesToSave)
		{
			var options = string.Join(",", _suggestedProperties);
			property["hint"] = (int)PropertyHint.TypeString;
			property["hint_string"] = $"{(int)Variant.Type.String}/{(int)PropertyHint.Enum}:{options}";
		}
	}

	public Dictionary GetSaveDict()
	{
		var parent = GetParent();
		var nodeData = new Dictionary();
		foreach (var prop in PropertiesToSave)
		{
			GD.Print("Saving property: " + prop);
			var value = parent.Get(prop);
			if (value.VariantType == Variant.Type.Nil)
			{
				GD.Print("Nil property: " + prop);
				continue;
			}
			nodeData[prop] = value;
		}
		
		return nodeData;
	}

	public void ApplySaveDict(Dictionary saveDict)
	{
		var parent = GetParent();
		foreach (var prop in saveDict)
		{
			var value = parent.Get(prop.Key.AsString());
			if (value.VariantType == Variant.Type.Nil)
			{
				GD.Print("Nil property: " + prop);
				continue;
			}
			parent.Set(prop.Key.AsString(), value);
		}
	}
}
