using Godot;

namespace MagicFarmer.scripts.components.entity;

public partial class GlowEmissionMapController : Node2D
{
	[Export] public AnimatedSprite2D Sprite;
	[Export] public AnimatedSprite2D GlowSprite;
	private ShaderMaterial _glowShader;

	public override void _Ready()
	{
		var material = Sprite.GetMaterial();
		if (material is ShaderMaterial shaderMaterial)
		{
			_glowShader = shaderMaterial;
		}
		Sprite.FrameChanged += SpriteFrameChanged;
	}

	private void SpriteFrameChanged()
	{
		if (GlowSprite == null) return;
		var frame = Sprite.Frame;
		var texture = GlowSprite.SpriteFrames.GetFrameTexture(Sprite.Animation, frame);

		if (texture == null)
		{
			_glowShader.SetShaderParameter("use_overlay", false);
			return;
		}
		_glowShader.SetShaderParameter("glow_map_tex", texture);
		_glowShader.SetShaderParameter("use_overlay", true);
	}
}
