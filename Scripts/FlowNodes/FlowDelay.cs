using Godot;
using System;

public partial class FlowDelay : FlowNode
{
	[Export]
	public double timeToWait;
	protected double timeCount;
	
	public override void Play()
	{
		timeCount = timeToWait;
		base.Play();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (isFlowing)
		{
			timeCount -= delta;
			if (timeCount <= 0)
			{
				End();
			}
		}
	}
}
