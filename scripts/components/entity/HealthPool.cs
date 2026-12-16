using System.Linq;
using Godot;
using RPG.scripts.globals;

namespace MagicFarmer.scripts.ui;

[GlobalClass]
[Tool]
public partial class HealthPool : Control
{
	[Signal] public delegate void DeadEventHandler();
	[Signal] public delegate void HealthChangedEventHandler(int currentHealth, int baseHealth);
	
	
	private GlobalHandler _global;

	private int _baseHealth;
	[Export]
	public int BaseHealth
	{
		get => _baseHealth;
		set
		{
			_baseHealth = value;
			SetHealthBar(CurrentHealth, BaseHealth);
		}
	}

	private int _currentHealth;
	[Export]
	public int CurrentHealth
	{
		get => _currentHealth;
		set
		{
			_currentHealth = value;
			SetHealthBar(CurrentHealth, BaseHealth);
		}
	}
	
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		ProcessMode = ProcessModeEnum.Always;
		_global = GetTree().GetRoot().GetChildren().OfType<GlobalHandler>().FirstOrDefault();
	}

	public void SetHealthBar(int currentHealth, int baseHealth = -1)
	{
		if (baseHealth < 0)
		{
			_baseHealth = currentHealth;
		}
		else
		{
			_baseHealth = baseHealth;
		}
		_currentHealth = currentHealth;
		EmitSignal(SignalName.HealthChanged, CurrentHealth, BaseHealth);
	}

	public void AddBaseHealth(int baseHealthAddition)
	{
		if (baseHealthAddition >= 0)
		{
			CurrentHealth += baseHealthAddition;
		}
		BaseHealth += baseHealthAddition;
		if (BaseHealth < 0)
		{
			BaseHealth = 0;
			CallDeferred(nameof(EmitDead));
		}
		if (CurrentHealth > BaseHealth)
		{
			CurrentHealth = BaseHealth;
		}

		SetHealthBar(CurrentHealth, BaseHealth);
	}

	public void AddCurrentHealth(int currentHealth)
	{
		if (currentHealth < 0 && CurrentHealth <= 0) return;
		CurrentHealth += currentHealth;
		if (CurrentHealth > BaseHealth)
		{
			CurrentHealth = BaseHealth;
		}

		if (CurrentHealth <= 0)
		{
			CurrentHealth = 0;
			CallDeferred(nameof(EmitDead));
		}
		SetHealthBar(CurrentHealth, BaseHealth);
	}
	
	public int GetBaseHealth()
	{
		return BaseHealth;
	}
	public int GetCurrentHealth()
	{
		return CurrentHealth;
	}
	
	public void EmitDead()
	{
		EmitSignal(SignalName.Dead);
	}
}
