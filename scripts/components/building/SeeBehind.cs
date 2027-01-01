using Godot;
using System;
using MagicFarmer.scripts;

public partial class SeeBehind : Node2D
{
	[Export] public Node2D Node {get; set;}
	[Export] public Area2D Area {get; set;}
	[Export(PropertyHint.Range, "0,1")] public float TargetAlpha { get; set; } = 0.5f;
	[Export] public float TimeToChangeAlpha { get; set; } = 0.25f;
	
	private float _startingAlpha;

	public override void _Ready()
	{
		_startingAlpha = Node.Modulate.A;
	}

	private void _on_Area2D_body_entered(Node2D body)
	{
		if (body is not Player) return;
		var tween = Node.CreateTween();
		
		tween.TweenProperty(Node, "modulate", new Color(Node.Modulate, TargetAlpha), TimeToChangeAlpha);
	}

	private void _on_Area2D_body_exited(Node2D body)
	{
		if (body is not Player) return;
		var tween = Node.CreateTween();
		tween.TweenProperty(Node, "modulate", new Color(Node.Modulate, _startingAlpha), TimeToChangeAlpha);
	}
	
	public override void _EnterTree()
	{
		base._EnterTree();
		Area.BodyEntered += _on_Area2D_body_entered;
		Area.BodyExited += _on_Area2D_body_exited;
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		Area.BodyEntered -= _on_Area2D_body_entered;
		Area.BodyExited -= _on_Area2D_body_exited;
	}
}
