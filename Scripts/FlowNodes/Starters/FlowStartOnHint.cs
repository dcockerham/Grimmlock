using Godot;
using System;

public partial class FlowStartOnHint : FlowNode
{
	[Export]
	public string categoryId;
	[Export]
	public int hintsToActivate;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		CompassManager.instance.HintCounted += OnHintCounted;
	}
	
	public void OnHintCounted(string stringId, int hintCount)
	{
		if (this.enabled && stringId == categoryId && hintCount >= hintsToActivate)
		{
			Play();
		}
	}
	
	public override void Play()
	{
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
