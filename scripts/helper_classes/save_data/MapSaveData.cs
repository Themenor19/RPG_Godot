using System;
using Godot;
using Godot.Collections;
using RPG.scripts.helper_classes.save_data;

namespace MagicFarmer.scripts.helper_classes.save_data;

public partial class MapSaveData : AbcSave
{
	private const string MapsArrayKey = "MapsArray";
	
	public Dictionary Map { get; set; }
	
	protected override Dictionary DataToSave()
	{
		Dictionary map = new Dictionary
		{
			[MapsArrayKey] = Map
		};
		return map;
	}

	protected override Error DataFromSave(Dictionary data)
	{
		var error = VerifySave(data);
		if (error != Error.Ok) return error;

		try
		{
			Map = (Dictionary)data[MapsArrayKey];

			return Error.Ok;
		}
		catch
		{
			return Error.ParseError;
		}
	}

	protected override Error VerifySave(Dictionary data)
	{
		if (!data.Keys.Contains(MapsArrayKey))
		{
			return Error.ParseError;
		}
		
		return Error.Ok;
	}
}

public partial class MapObject: Resource
{
	private const string UidKey = "Uid";
	private const string DataKey = "Data";
	public string Uid { get; set; }
	public Dictionary Data { get; set; }
	
	public Dictionary GetSaveDict()
	{
		return new Dictionary
		{
			[UidKey] = Uid,
			[DataKey] = Data
		};
	}

	public Error FromSave(Dictionary data)
	{
		try
		{
			Uid = (string)data[UidKey];
			Data = (Dictionary)data[DataKey];
			return Error.Ok;
		}
		catch
		{
			return Error.ParseError;
		}
	}
}
