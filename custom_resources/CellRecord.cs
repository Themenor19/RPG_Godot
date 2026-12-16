using Godot;

namespace MagicFarmer.custom_resources;

public partial class CellRecord : Resource
{
    public Vector2I Coords { get; set; }
    
    public int TerrainSet { get; set; }
    public int Terrain {get; set;}
}