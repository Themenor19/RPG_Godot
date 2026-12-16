using System.Linq;
using Godot;
using RPG.scripts.globals;

namespace RPG.scripts.ui;

public partial class MainMenu : Control
{
	[Export] public Button NewButton;
	[Export] public ButtonBase Load;
	[Export] public Button ExitButton;
	[Export] public ButtonBase Control;
	[Export] public string ControlButtonScene;
	[Export(PropertyHint.File, "*.tscn")]
	public string LoadMenuScene;
	[Export] public string StarterScene;
	[Export] public string MainMenuScene;
	[Export] public Camera2D MenuCamera;

	private GlobalHandler _global;

	public override void _Ready()
	{
		_global = GetNode<GlobalHandler>("/root/GlobalHandler");
		if (_global == null) return;
		var parent = _global.PlayerNode?.GetParent();
		parent?.RemoveChild(_global.PlayerNode);
		MenuCamera.MakeCurrent();
	}

	private void _on_new_pressed()
	{
		_global.SaveManager.NewSave();
		_global.PlayerMoveScenes(string.IsNullOrEmpty(_global.CurrentLevelUid) ? StarterScene : _global.CurrentLevelUid);
	}

	private void _on_load_pressed()
	{
		/*GD.Print("Load pressed");
		_global.SaveManager.SaveName = "save 2";
		_global.SaveManager.BinaryLoadSave();
		_global.PlayerMoveScenes(string.IsNullOrEmpty(_global.CurrentLevelUid) ? StarterScene : _global.CurrentLevelUid, position: _global.SaveManager.SavedPlayerPosition);*/
		_global.QueueLevelAndMove(LoadMenuScene, levelSceneOverride: MainMenuScene, transition:false);
	}

	private void _on_exit_pressed()
	{
		GetTree().Quit();
	}

	private void _on_control_pressed()
	{
		_global.QueueLevelAndMove(ControlButtonScene, levelSceneOverride: MainMenuScene, transition:false);
	}

	public override void _EnterTree()
	{
		base._EnterTree();
		NewButton.Pressed += _on_new_pressed;
		Control.Pressed += _on_control_pressed;
		Load.Pressed += _on_load_pressed;
		ExitButton.Pressed += _on_exit_pressed;
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		NewButton.Pressed -= _on_new_pressed;
		Control.Pressed -= _on_control_pressed;
		Load.Pressed -= _on_load_pressed;
		ExitButton.Pressed -= _on_exit_pressed;
	}
}
