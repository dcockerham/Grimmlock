using Godot;
using System;

public partial class FlowBranch : FlowNode
{
	[Export]
	public Godot.Collections.Array<string> flagIds;
	[Export]
	public Godot.Collections.Array<FlowNode> branchNodes;
	
	public override void Play()
	{
		int i = 0;
		foreach (FlowNode branchNode in branchNodes)
		{
			if (i >= flagIds.Count || !FlagManager.instance.GetFlag(flagIds[i]))
			{
				nextNode = branchNodes[i];
				break;
			}
			i++;
		}
		base.Play();
		End();
	}
}
