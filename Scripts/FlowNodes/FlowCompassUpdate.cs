using Godot;
using System;

public partial class FlowCompassUpdate : FlowNode
{
	[Export]
	public string categoryId;
	[Export]
	public int hintModifier = 0;
	[Export]
	public Godot.Collections.Array<CompassTarget> targetsToDisable;
	[Export]
	public Godot.Collections.Array<CompassTarget> targetsToEnable;
	
	public override void Play()
	{
		if (!String.IsNullOrEmpty(categoryId) && hintModifier != 0)
		{
			CompassManager.instance.UpdateHint(categoryId, hintModifier);
		}
		
		foreach (CompassTarget target in targetsToDisable)
		{
			if (target != null)
			{
				target.DisableTarget();
			}
		}
		
		foreach (CompassTarget target in targetsToEnable)
		{
			if (target != null)
				target.EnableTarget();
		}
		
		base.Play();
		End();
	}
}
