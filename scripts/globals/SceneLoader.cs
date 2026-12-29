using System;
using System.Linq;
using Godot;
using MagicFarmer.scripts.ui;
using Array = Godot.Collections.Array;

namespace RPG.scripts.globals;

public partial class SceneLoader : Node2D
{
	private bool _isCurrentlyLoading;

	[Signal]
	public delegate void ProgressChangedEventHandler(float progress);

	[Signal]
	public delegate void LoadFinishedEventHandler(Node newSceneRoot, Vector2 spawnLocation); // Added parameter here

	[Export] public Node2D LevelContainer;

	public PackedScene LoadingScreen;
	public PackedScene LoadedResource;
	public string ScenePath;
	public bool UseSubThreads = true;

	private Array _progress = new();
	private LoadingScreen _currentLoadingScreen; // Store a reference to clean it up
	private GlobalHandler _global;
	private Vector2? _spawnLocation;
	private bool _saveLevels = true;


	public override void _Ready()
	{
		_global = GetTree().GetRoot().GetChildren().OfType<GlobalHandler>().FirstOrDefault();
		LoadingScreen = GD.Load<PackedScene>("uid://bjuwbq07tri2f");
		SetProcess(false);
	}

	public void LoadScene(string scenePath, bool transition = true, bool saveLevels = true,
		Vector2? spawnLocation = null)
	{
		if (_isCurrentlyLoading)
		{
			GD.Print("Bypassing duplicate LoadScene request. Already loading a scene!");
			return;
		}

		_spawnLocation = spawnLocation;
		_saveLevels = saveLevels;

		_isCurrentlyLoading = true;
		ScenePath = scenePath;

		if (transition)
		{
			GD.Print("Transitioning to scene");
			_currentLoadingScreen = LoadingScreen.Instantiate<LoadingScreen>();
			AddChild(_currentLoadingScreen);

			_currentLoadingScreen.LoadingScreenReady += StartLoad;
		}
		else
		{
			GD.Print("Loading scene without transition");
			if (IsInstanceValid(_currentLoadingScreen) && !_currentLoadingScreen.IsQueuedForDeletion())
			{
				try
				{
					_currentLoadingScreen.CallDeferred("queue_free");
				}
				catch (Exception e)
				{
					GD.Print(e.ToString());
				}
			}

			_currentLoadingScreen = null;
			StartLoad();
		}
	}

	public void StartLoad()
	{
		try
		{
			GC.Collect();
			GC.WaitForPendingFinalizers();
			_currentLoadingScreen?.LoadingScreenReady -= StartLoad;
			GD.Print("Loading scene started");
			var state = ResourceLoader.LoadThreadedRequest(ScenePath, "", UseSubThreads);
			if (state == Error.Ok)
			{
				GD.Print("State is ok");
				SetProcess(true);
			}
			else
			{
				GD.Print(state.ToString());
			}
		}
		catch (Exception e)
		{
			GD.Print(e.ToString());
		}
	}

	public override void _Process(double delta)
	{
		var loadStatus = ResourceLoader.LoadThreadedGetStatus(ScenePath, _progress);

		if (_progress.Count > 0)
			EmitSignal(SignalName.ProgressChanged, _progress[0].AsSingle());

		switch (loadStatus)
		{
			case ResourceLoader.ThreadLoadStatus.InvalidResource:
			case ResourceLoader.ThreadLoadStatus.Failed:
				GD.Print("Loading scene failed");
				SetProcess(false);
				_currentLoadingScreen.QueueFree(); // Clean up if failed
				break;

			case ResourceLoader.ThreadLoadStatus.Loaded:
				GD.Print("Scene loaded");
				SetProcess(false);
				LoadedResource = ResourceLoader.LoadThreadedGet(ScenePath) as PackedScene;
				GD.Print(LoadedResource);

				if (LoadedResource != null)
				{
					GD.Print("Resource is not null");
					var levelChildren = LevelContainer.GetChildren();
					var newSceneInstance = LoadedResource.Instantiate();


					LevelContainer.AddChild(newSceneInstance);

					if (newSceneInstance is MagicFarmer.scripts.Level newLevel)
					{
						var error = _global.SaveManager.LoadLevelSave(newLevel);
						if (error == Error.DoesNotExist)
						{
							newLevel.Init();
						}
					}
					
					foreach (var child in levelChildren)
					{
						if (child is MagicFarmer.scripts.Level level)
						{
							if (_saveLevels) _global.SaveManager.SaveLevel(level);
						}
						child.QueueFree();
					}
					
					if (_currentLoadingScreen != null)
					{
						ProgressChanged -= _currentLoadingScreen.OnProgressChanged;
						_currentLoadingScreen.OnLoadFinished();
					}

					// 4. Reset the state tracker lock once everything finishes cleanly
					_isCurrentlyLoading = false;

					Vector2 spawnLocation = _spawnLocation ?? default;
					GD.Print("Scene Setup ready");
					EmitSignal(SignalName.LoadFinished, newSceneInstance, spawnLocation);
				}

				break;
		}
	}
}
