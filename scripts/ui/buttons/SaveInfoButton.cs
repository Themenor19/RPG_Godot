using System.Linq;
using Godot;
using RPG.scripts.globals;
using RPG.scripts.ui;

namespace MagicFarmer.scripts.ui.buttons;

[Tool]
[GlobalClass]
public partial class SaveInfoButton : ButtonBase
{
	private string _saveName = "";
	
	[Export]
	public string SaveName
	{
		get => _saveName;
		set
		{
			_saveName = value;
			Text = _saveName;
		}
	}
	[Export] public string SavePath { get; set; }

	private GlobalHandler _global;

	private void OnButtonPressed()
	{
		_global?.SaveManager.BinaryLoadSave(SavePath);
	}
	
	public override void _EnterTree()
	{
		_global = GetTree().GetRoot().GetChildren().OfType<GlobalHandler>().FirstOrDefault();
		Pressed += OnButtonPressed;
	}
}
