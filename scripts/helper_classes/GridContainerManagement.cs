using Godot;

namespace MagicFarmer.scripts.helper_classes;

public partial class GridContainerManagement : Node
{
    public static void ClearGrid(GridContainer container)
    {
        foreach (var node in container.GetChildren())
        {
            node.QueueFree();
        }
    }
}