using Godot;
using RPG.scripts.ui;

namespace MagicFarmer.scripts.ui.menus;

public partial class TextEditPanel : NinePatchRect
{
	[Export] public int CharacterLimit = 32;
	[Export] public ButtonBase SaveButton;
	[Export] public ButtonBase ExitButton;
	[Export] public TextEdit TextEdit;
	[Export] public bool NewLine;


	[Signal]
	public delegate void SavePressedEventHandler(string text);
	[Signal]
	public delegate void ExitPressedEventHandler();
	
	private void _on_save_button_pressed()
	{
		CheckTextLength();
		if (string.IsNullOrWhiteSpace(TextEdit.Text)) return;
		EmitSignal(SignalName.SavePressed, TextEdit.Text);
	}

	private void _on_exit_button_pressed()
	{
		EmitSignal(SignalName.ExitPressed);
	}

	private void CheckTextLength()
	{
		if (TextEdit.Text.Length > CharacterLimit)
		{
			TextEdit.Text = TextEdit.Text[..CharacterLimit];
		}

		if (string.IsNullOrWhiteSpace(TextEdit.Text[^1].ToString()))
		{
			TextEdit.Text = TextEdit.Text[..^1];
		}
	}
	
	private void _on_text_edited()
	{
		CheckTextLength();
	}
	
	public override void _EnterTree()
	{
		TextEdit.TextChanged += _on_text_edited;
		SaveButton.Pressed += _on_save_button_pressed;
		ExitButton.Pressed += _on_exit_button_pressed;
	}
}
