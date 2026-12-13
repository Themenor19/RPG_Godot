using Godot;
using MagicFarmer.scripts.components.enemy;
using RPG.custom_resources.enemy_spawner_presets;

namespace RPG.scripts.spawners;

[GlobalClass]
public partial class EnemySpawner : Node2D
{
	[Export] public BaseEnemySpawnerPreset Preset;
	[Export] public Node Container;

	public void SpawnPreset()
	{
		for (int i = 0; i < Preset.NumberOfEnemies; i++)
		{
			var temp = Preset.Enemy.Instantiate<BaseEnemy>();
			temp.Visible = false;
			if (Container != null)
			{
				Container.AddChild(temp);
			}
			else
			{
				AddChild(temp);
			}
			temp.Init();
			temp.GlobalPosition = GlobalPosition;
			temp.ResetPhysicsInterpolation();
			temp.Visible = true;
		}
	}
}
