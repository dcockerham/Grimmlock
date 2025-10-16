using Godot;
using System;

public partial class FlowStartOnApproach : FlowNode
{
	public override void Play()
	{
		base.Play();
		End();
	}
	
	// signal method connected to body_entered()
	void OnBodyEntered(Node2D body)
	{
		if (this.enabled && body.IsInGroup("player"))
		{
			Play();
		}
	}
}
