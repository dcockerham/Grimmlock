using Godot;
using System;

public partial class FlowStarterOnHint : FlowNode
{
	[Export]
	public string categoryId;
	[Export]
	public int hintsToActivate;
	
	[Export]
	public Godot.Collections.Array<Node2D> targetsToShow;
	[Export]
	public Godot.Collections.Array<FlowNode> flowsToEnable;
	[Export]
	public Godot.Collections.Array<CollisionShape2D> collidersToEnable;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		CompassManager.instance.HintCounted += OnHintCounted;
	}
	
	public void OnHintCounted(string stringId, int hintCount)
	{
		if (this.enabled && stringId == categoryId && hintCount >= hintsToActivate)
		{
			//GD.Print("We got enough hints, play the flow!");
			Play();
		}
	}
	
	public override void Play()
	{
		foreach (Node2D target in targetsToShow)
		{
			target.SetVisible(true);
		}
		foreach (FlowNode flow in flowsToEnable)
		{
			flow.enabled = true;
		}
		foreach (CollisionShape2D collider in collidersToEnable)
		{
			collider.SetDisabled(false);
		}
		
		base.Play();
		End();
	}
	
	public override void End()
	{
		base.End();
		enabled = false;
		CompassManager.instance.HintCounted -= OnHintCounted;
	}
}
