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
	[Export] public string StarterScene;
	[Export] public string MainMenuScene;

	private GlobalHandler _global;

	public override void _Ready()
	{
		_global = GetTree().GetRoot().GetChildren().OfType<GlobalHandler>().FirstOrDefault();
		if (_global == null) return;
		var parent = _global.PlayerNode?.GetParent();
		parent?.RemoveChild(_global.PlayerNode);
	}

	private void _on_start_pressed()
	{
		GD.Print("Start pressed");
		_global.PlayerMoveScenes(string.IsNullOrEmpty(_global.CurrentLevelUid) ? StarterScene : _global.CurrentLevelUid, position: _global.SavedPlayerPosition);
	}

	private void _on_exit_pressed()
	{
		GetTree().Quit();
	}

	private void OnControlPressed()
	{
		_global.QueueLevelAndMove(ControlButtonScene, levelSceneOverride: MainMenuScene, transition:false);
	}

	public override void _EnterTree()
	{
		base._EnterTree();
		Control.Pressed += OnControlPressed;
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		Control.Pressed -= OnControlPressed;
	}
}
