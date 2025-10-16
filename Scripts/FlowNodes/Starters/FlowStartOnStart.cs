using Godot;
using System;

public partial class FlowStartOnStart : FlowNode
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		base._Ready();
		
		if (this.enabled)
		{
			Play();
		}
	}
	
	public override void Play()
	{
		base.Play();
		End();
	}
}
