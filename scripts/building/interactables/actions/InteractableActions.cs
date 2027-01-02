using System;
using System.Threading.Tasks;
using Godot;
using RPG.scripts.globals;

namespace MagicFarmer.scripts.building.interactables;

[GlobalClass]
public partial class InteractableActions : Node2D
{
    public Func<Task> Action = () =>  Task.CompletedTask;
    protected GlobalHandler Global;

    public override void _Ready()
    {
        Global = GetNode<GlobalHandler>("/root/GlobalHandler");
    }
}