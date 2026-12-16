using Godot;
using Godot.Collections;

namespace MagicFarmer.custom_resources;

public partial class TileMapRecord: Resource
{
    public Dictionary<string, Array<CellRecord>> CellRecords { get; set; } = new();
}