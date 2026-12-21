using Godot;
using System;
using System.IO;
using System.Linq;
using MagicFarmer.scripts.helper_classes;
using MagicFarmer.scripts.ui.buttons;
using MagicFarmer.scripts.ui.menus;
using RPG.scripts.globals;
using RPG.scripts.ui;

public partial class LoadMenu : Control
{
	[Export(PropertyHint.File,"*.tscn")]
	public string SaveInfoButton {get; set;}
	[Export]
	public GridContainer SavesContainer {get; set;}
	[Export] ConfirmationPanel ConfirmationPanel {get; set;}
	[Export] TextEditPanel RenamePanel {get; set;}
	
	[Export] HBoxContainer ActionButtonContainer {get; set;}
	[Export] ButtonBase LoadButton {get; set;}
	[Export] ButtonBase EditButton {get; set;}
	[Export] ButtonBase DeleteButton {get; set;}
	
	[Export]
	public ButtonBase ExitButton {get; set;}
	
	private GlobalHandler _global;

	private string _saveSelected;
	private SaveInfoButton _saveInfoButtonSelected;
	private bool _editing;

	public override void _Ready()
	{
		ReloadSaves();
	}

	private void ReloadSaves()
	{
		ResetMenuUi();
		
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

	private void ResetMenuUi()
	{
		ConfirmationPanel.Visible = false;
		ActionButtonContainer.Visible = false;
		RenamePanel.Visible = false;
		_saveSelected = "";
		_saveInfoButtonSelected?.SetSelected(false);
		_saveInfoButtonSelected = null;
	}
	
	private void _on_exit_pressed()
	{
		_global.PopLevelAndMove(transition: false, usePosition: false);
	}

	private void _save_button_pressed(string saveName, SaveInfoButton saveInfoButton)
	{
		try
		{
			if (saveName == _saveSelected)
			{
				ResetMenuUi();
				return;
			}
			ActionButtonContainer.Visible = true;
			_saveSelected = saveName;
			_saveInfoButtonSelected?.SetSelected(false);
			_saveInfoButtonSelected = saveInfoButton;
			_saveInfoButtonSelected?.SetSelected(true);
		}
		catch (Exception e)
		{
			Console.WriteLine(e);
			ResetMenuUi();
		}
	}

	private void _on_edit_button_pressed()
	{
		if (_editing) return;
		_editing = true;
		RenamePanel.Visible = true;
		RenamePanel.TextEdit.Text = _saveSelected;
		RenamePanel.SavePressed += _on_rename_save_button_pressed;
		RenamePanel.ExitPressed += _on_rename_exit_button_pressed;
	}

	private void _on_load_button_pressed()
	{
		_global.SaveManager.SaveName = _saveSelected;
		_global.SaveManager.BinaryLoadSave();
		_global.PlayerMoveScenes(_global.CurrentLevelUid, position: _global.SaveManager.SavedPlayerPosition);
	}
	
	private void _on_delete_button_pressed()
	{
		ConfirmationPanel.Visible = true;
		ConfirmationPanel.DecisionMade += DeleteConfirmation;
	}

	private void DeleteConfirmation(bool decision)
	{
		ConfirmationPanel.Visible = false;
		ConfirmationPanel.DecisionMade -= DeleteConfirmation;
		if (!decision) return;

		string path = $"{SaveManager.BaseSavePath}/{_saveSelected}";
		string pathGlobalized = ProjectSettings.GlobalizePath(path);
		
		try
		{
			if (Directory.Exists(pathGlobalized))
			{
				Directory.Delete(pathGlobalized, true);
			}
		}
		catch (Exception e)
		{
			Console.WriteLine(e);
		}
		
		ReloadSaves();
	}

	private void _on_rename_save_button_pressed(string saveName)
	{
		try
		{
			var oldPath =  $"{SaveManager.BaseSavePath}/{_saveSelected}";
			var newPath = $"{SaveManager.BaseSavePath}/{saveName}";
			if (DirAccess.DirExistsAbsolute(oldPath))
			{
				DirAccess.RenameAbsolute(oldPath, newPath);
			}
		}
		catch (Exception e)
		{
			Console.WriteLine(e);
		}
		
		RenamePanel.Visible = false;
		_editing = false;
		RenamePanel.SavePressed -= _on_rename_save_button_pressed;
		RenamePanel.ExitPressed -= _on_rename_exit_button_pressed;
		RenamePanel.TextEdit.Text = "";
		ReloadSaves();
	}

	private void _on_rename_exit_button_pressed()
	{
		RenamePanel.Visible = false;
		_editing = false;
		RenamePanel.SavePressed -= _on_rename_save_button_pressed;
		RenamePanel.ExitPressed -= _on_rename_exit_button_pressed;
		RenamePanel.TextEdit.Text = "";
	}
	
	public override void _EnterTree()
	{
		_global = GetTree().GetRoot().GetChildren().OfType<GlobalHandler>().FirstOrDefault();
		ExitButton.Pressed += _on_exit_pressed;
		LoadButton.Pressed += _on_load_button_pressed;
		DeleteButton.Pressed += _on_delete_button_pressed;
		EditButton.Pressed += _on_edit_button_pressed;
	}

	public override void _ExitTree()
	{
		ExitButton.Pressed -= _on_exit_pressed;
		LoadButton.Pressed -= _on_load_button_pressed;
		DeleteButton.Pressed -= _on_delete_button_pressed;
		EditButton.Pressed -= _on_edit_button_pressed;
	}
}
