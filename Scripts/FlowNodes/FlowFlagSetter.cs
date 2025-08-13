using Godot;
using System;

public partial class FlowFlagSetter : FlowNode
{
	[Export]
	string flagId;
	[Export]
	public bool flagValue = true;
	
	public override void Play()
	{
		FlagManager.instance.SetFlag(flagId, flagValue);
		base.Play();
		End();
	}
}
