using Godot;
using System;

public partial class FlowSoundEffect : FlowNode
{
	[Export]
	AudioStreamPlayer soundEffect;
	[Export]
	bool pauseFlowUntilSoundIsDone = false;
	
	public override void Play()
	{
		if (pauseFlowUntilSoundIsDone)
		{
			soundEffect.Finished += End;
		}
		soundEffect.Play();
		
		base.Play();
		if (!pauseFlowUntilSoundIsDone)
		{
			End();
		}
	}
	
	public override void End()
	{
		if (pauseFlowUntilSoundIsDone)
		{
			soundEffect.Finished -= End;
		}
		base.End();
	}
}
