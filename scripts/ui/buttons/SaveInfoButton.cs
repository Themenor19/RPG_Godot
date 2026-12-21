using System.Linq;
using Godot;
using RPG.scripts.globals;
using RPG.scripts.ui;

namespace MagicFarmer.scripts.ui.buttons;

[Tool]
[GlobalClass]
public partial class SaveInfoButton : ButtonBase
{
	[Signal]
	public delegate void SaveSelectedEventHandler(string saveName, SaveInfoButton saveInfo);
	private string _saveName = "";
	
	//The save name/the folder name. Set this to also set the text of the button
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
	
	private GlobalHandler _global;

	private void OnButtonPressed()
	{
		EmitSignal(SignalName.SaveSelected, SaveName, this);
	}
	
	public override void _EnterTree()
	{
		_global = GetTree().GetRoot().GetChildren().OfType<GlobalHandler>().FirstOrDefault();
		Pressed += OnButtonPressed;
	}
}
