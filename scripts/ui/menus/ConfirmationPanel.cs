using Godot;
using System;
using RPG.scripts.ui;

public partial class ConfirmationPanel : ColorRect
{
	[Export] public ButtonBase ConfirmButton;
	[Export] public ButtonBase CancelButton;

	[Signal]
	public delegate void DecisionMadeEventHandler(bool decision);
	
	private void _on_confirmButton_pressed()
	{
		EmitSignal(SignalName.DecisionMade, true);
	}

	private void _on_cancelButton_pressed()
	{
		EmitSignal(SignalName.DecisionMade, false);
	}

	public override void _EnterTree()
	{
		base._EnterTree();
		ConfirmButton.Pressed += _on_confirmButton_pressed;
		CancelButton.Pressed += _on_cancelButton_pressed;
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		ConfirmButton.Pressed -= _on_confirmButton_pressed;
		CancelButton.Pressed -= _on_cancelButton_pressed;
	}
}
