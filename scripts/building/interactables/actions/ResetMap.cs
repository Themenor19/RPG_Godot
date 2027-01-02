using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using MagicFarmer.scripts.globals;
using RPG.scripts.globals;

namespace MagicFarmer.scripts.building.interactables;

[GlobalClass]
public partial class ResetMap : InteractableActions
{
	[Export] public MapIds MapId = MapIds.None;
	[Export] public StringName MapName;
	
	public override void _Ready()
	{
		base._Ready();
		Action = ResetMapTask;
	}

	private Task ResetMapTask()
	{
		try
		{
			try
			{
				Map.DeleteMap(Global.SaveManager.SavePath, MapId);
			}
			catch
			{
				GD.PrintErr("No Map found for " + MapId);
			}

			try
			{
				var temp = Global.SaveManager.SavedLevels.FirstOrDefault(s => s[SaveManager.LevelNameKey].AsString() == MapName);
				if (temp != null)
				{
					Global.SaveManager.SavedLevels.Remove(temp);
				}
			}
			catch
			{
				GD.PrintErr("No Levels found for " + MapId);
			}

			return Task.CompletedTask;
		}
		catch (Exception e)
		{
			return Task.FromException(e);
		}
	}
}
