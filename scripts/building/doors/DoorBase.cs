using System;
using System.Threading.Tasks;
using Godot;

namespace RPG.scripts.building.doors;

[Tool]
public partial class DoorBase : Building
{
	
	[Export] public AnimatedSprite2D Sprite;
	[Export] public CollisionShape2D CollisionShape2D;

	private bool _canOpen = true;
	[Export] public bool CanOpen
	{
		get => _canOpen;
		set
		{
			_canOpen = value;
			SetInteractable(_canOpen);
		}
	}
	
	private InteractionArea _interactionArea;
	[Export]
	public InteractionArea InteractionArea
	{
		get => _interactionArea;
		set
		{
			_interactionArea = value;
			SetInteractable(CanOpen);
		}
	}
	[Export] public AnimationPlayer AnimationPlayer;

	private bool _doorOpened;
	[Export]
	public bool DoorOpened
	{
		get => _doorOpened;
		set
		{
			_doorOpened = value;
			HandleRotation();
		}
	}

	public override void HandleRotation()
	{
		if (AnimationPlayer == null || !IsNodeReady()) return;
		var openedString = DoorOpened ? "opened" : "closed";
		AnimationPlayer.Play($"{openedString}_{Rotation.ToString()}");
	}

	public void SetInteractable(bool interactable)
	{
		InteractionArea?.CanInteract = interactable;
	}

	public override void _Ready()
	{
		base._Ready();
		HandleRotation();
		InitInteraction();
	}

	private void InitInteraction()
	{
		InteractionArea.Interact = () =>
		{
			try
			{
				DoorOpened = !DoorOpened;
				return Task.CompletedTask;
			}
			catch (Exception e)
			{
				return Task.FromException(e);
			}
		};
	}
	
	
}
