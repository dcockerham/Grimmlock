using Godot;
using System;

public partial class FlowNode : Node
{
	public bool isFlowing = false;
	[Export]
	public FlowNode nextNode;
	[Export]
	public bool interruptGameplay = true;
	[Export]
	public bool simultaneousFlow = false;
	[Export]
	public bool enabled = true;

	public virtual void Play()
	{
		FlowManager.instance.StartFlow(interruptGameplay);
		isFlowing = true;

		if (simultaneousFlow)
		{
			if (nextNode != null)
			{
				FlowManager.instance.PrepareNode(nextNode, interruptGameplay);
			}
			else
			{
				FlowManager.instance.EndFlow();
			}
		}
	}

	public virtual void End()
	{
		isFlowing = false;

		if (!simultaneousFlow)
		{
			if (nextNode != null && nextNode.enabled)
			{
				FlowManager.instance.PrepareNode(nextNode, interruptGameplay);
			}
			else
			{
				FlowManager.instance.EndFlow();
			}
		}
	}

	public virtual void PressConfirm()
	{
		// does nothing here, is overridden in relevant children
	}
}
