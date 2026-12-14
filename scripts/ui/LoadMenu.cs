using Godot;
using System;
using System.Linq;
using MagicFarmer.scripts.helper_classes;
using MagicFarmer.scripts.ui.buttons;
using RPG.scripts.globals;
using RPG.scripts.ui;

public partial class LoadMenu : Control
{
	[Export(PropertyHint.File,"*.tscn")]
	public string SaveInfoButton {get; set;}
	[Export]
	public GridContainer SavesContainer {get; set;}
	[Export]
	public ButtonBase ExitButton {get; set;}
	
	private GlobalHandler _global;

	private string _saveSelected;

	public override void _Ready()
	{
		GridContainerManagement.ClearGrid(SavesContainer);
		_global = GetNode<GlobalHandler>("/root/GlobalHandler");
		string[] saves = _global.SaveManager.GetSaves();
		if (saves == null) return;

		try
		{
			var buttonReference = GD.Load<PackedScene>(SaveInfoButton);
			foreach (string s in saves)
			{
				try
				{
					var node = buttonReference.Instantiate<SaveInfoButton>();
					node.SaveName = s;
					SavesContainer.AddChild(node);
					node.SaveSelected += _save_button_pressed;
				}
				catch (Exception e)
				{
					Console.WriteLine(e);
				}
			}
		}
		catch (Exception e)
		{
			Console.WriteLine(e);
		}
	}
	
	private void _on_exit_pressed()
	{
		_global.PopLevelAndMove(transition: false, usePosition: false);
	}

	private void _save_button_pressed(string saveName)
	{
		_global.SaveManager.SaveName = saveName;
		_global.SaveManager.BinaryLoadSave();
		_global.PlayerMoveScenes(_global.CurrentLevelUid, position: _global.SaveManager.SavedPlayerPosition);
	}
	
	public override void _EnterTree()
	{
		_global = GetTree().GetRoot().GetChildren().OfType<GlobalHandler>().FirstOrDefault();
		ExitButton.Pressed += _on_exit_pressed;
	}

	public override void _ExitTree()
	{
		ExitButton.Pressed -= _on_exit_pressed;
	}
}
