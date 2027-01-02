using MagicFarmer.scripts.spawners;
using RPG.scripts.globals;

namespace MagicFarmer.scripts.components.building;

public partial class HasEntrance : PlayerSpawner
{
  private GlobalHandler _global;
  public override void _EnterTree()
  {
	base._EnterTree();
	_global = GetNode<GlobalHandler>("/root/GlobalHandler");
	ParentLevel = _global.CurrentLevel;
	ParentLevel.PlayerSpawners.Add(this);
  }
}
