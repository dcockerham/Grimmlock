using Godot;
using System;

public partial class FlowEnabler : FlowNode
{
	[Export]
	public Godot.Collections.Array<Node2D> targetsToShow;
	[Export]
	public Godot.Collections.Array<FlowNode> flowsToEnable;
	[Export]
	public Godot.Collections.Array<CollisionShape2D> collidersToEnable;
	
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
	}
}
