using System;
using System.Threading.Tasks;
using Godot;
using Godot.Collections;
using RPG.scripts.building;
using RPG.scripts.globals;

namespace MagicFarmer.scripts.building.interactables;

[Tool]
public partial class InteractableBuilding : Building
{
	[Export] public AnimatedSprite2D Sprite;
	[Export] public InteractionArea InteractionArea;

	private string _interactionName;
	[Export]
	public string InteractionName
	{
		get => _interactionName;
		set
		{
			_interactionName = value;
			InteractionArea?.ActionName = _interactionName;
		}
	}
	[Export] public Array<InteractableActions> InteractableActions;

	public override void _Ready()
	{
		base._Ready();
		InteractionArea?.Interact = Interact;
	}

	public override void HandleRotation()
	{
		
	}

	private Task Interact()
	{
		try
		{
			Sprite?.AnimationFinished += DoActions;
			Sprite?.Play("interact");
			
			return Task.CompletedTask;
		}
		catch (Exception e)
		{
			return Task.FromException(e);
		}
	}

	private void DoActions()
	{
		Sprite?.AnimationFinished -= DoActions;
		foreach (var action in InteractableActions)
		{
			action.Action();
		}
	}
}
