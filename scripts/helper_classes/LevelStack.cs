using System.Collections.Generic;
using Godot;
namespace RPG.scripts.helper_classes;

public class LevelStack
{
    private List<LevelStackNode> _levelStack = [];

    public void QueueLevel(LevelStackNode levelStackNode)
    {
        _levelStack.Add(levelStackNode);
    }
    public LevelStackNode Pop()
    {
        var levelQueueNode = _levelStack[^1];
        _levelStack.RemoveAt(_levelStack.Count - 1);
        return levelQueueNode;
    }
}

public class LevelStackNode
{
    public string LevelUid { get; set; }
    public Vector2 Position { get; set; }
}