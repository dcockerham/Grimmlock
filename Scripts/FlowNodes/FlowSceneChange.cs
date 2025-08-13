using Godot;
using System;

public partial class FlowSceneChange : FlowNode
{
	[Export]
	public string pathToLoad;
	
	public override void Play()
	{
		//var newScene = sceneToLoad.Instantiate();
		var newScene = ResourceLoader.Load<PackedScene>(pathToLoad).Instantiate();
		var tree = GetTree();
		tree.Root.AddChild(newScene);
		var currentScene = tree.GetCurrentScene();
		tree.GetRoot().RemoveChild(currentScene);
		tree.SetCurrentScene(newScene);
		
		base.Play();
		End();
	}
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
