using Godot;
using System;

public partial class FlowHideObjects : FlowNode
{
	[Export]
	public Godot.Collections.Array<Node2D> targetsToHide;
	[Export]
	public Godot.Collections.Array<FlowNode> flowsToDisable;
	[Export]
	public Godot.Collections.Array<CollisionShape2D> collidersToDisable;
	
	public override void Play()
	{
		foreach (Node2D target in targetsToHide)
		{
			target.SetVisible(false);
		}
		foreach (FlowNode flow in flowsToDisable)
		{
			flow.enabled = false;
		}
		foreach (CollisionShape2D collider in collidersToDisable)
		{
			collider.SetDisabled(true);
		}
		
		base.Play();
		End();
	}
}
