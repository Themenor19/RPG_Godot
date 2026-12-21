using Godot;

namespace RPG.scripts.ui;

[Tool]
[GlobalClass]
public partial class ButtonBase : Button
{
	private Texture2D _buttonTexture;
	private Texture2D _buttonPressedTexture;

	[Export]
	public Texture2D ButtonTexture
	{
		get => _buttonTexture;
		set
		{
			_buttonTexture = value;
			SetButtonTexture(_buttonTexture, _buttonPressedTexture);
		}
	}

	[Export]
	public Texture2D ButtonPressedTexture
	{
		get => _buttonPressedTexture;
		set
		{
			_buttonPressedTexture = value;
			SetButtonTexture(_buttonTexture, _buttonPressedTexture);
		}
	}
	private void SetButtonTexture(Texture2D textureNormal, Texture2D texturePressed)
	{
		StyleBox styleBoxPressed = IsInstanceValid(texturePressed) 
			? new StyleBoxTexture { Texture = texturePressed } 
			: new StyleBoxEmpty();
		StyleBox styleBox = IsInstanceValid(textureNormal)
			? new StyleBoxTexture { Texture = textureNormal }
			: new StyleBoxEmpty();
		
		AddThemeStyleboxOverride("normal", styleBox);
		AddThemeStyleboxOverride("pressed", styleBox);
		AddThemeStyleboxOverride("hover", styleBoxPressed);
		AddThemeStyleboxOverride("hover_pressed", styleBox);

		GD.Print(styleBox);
		GD.Print(this.GetThemeStylebox("normal"));
	}

	public void SetSelected(bool selected)
	{
		SetButtonTexture(selected? ButtonPressedTexture : ButtonTexture, _buttonPressedTexture);
	}
}
