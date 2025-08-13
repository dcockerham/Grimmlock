using Godot;
using System;
using System.Collections.Generic;

public partial class FlowManager : Node
{
	public static FlowManager instance;
	protected Godot.Collections.Array<FlowNode> listeningNodes = [];
	
	protected bool pauseGameplayForFlow;
	protected bool unpauseGameplay;

	//protected Godot.Collections.Array<FlowNode> toPlayQueue = [];
	protected Queue<FlowNode> toPlayQueue = new Queue<FlowNode>();
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		instance = this;
	}

	public void HandleFlowInput(Godot.Collections.Array<bool> inputList)
	{
		bool confirmed = false;//inputList[(int)InputManager.ControlAction.ACTION_CONFIRM];

		if (confirmed)
		{
			foreach (FlowNode node in listeningNodes)
			{
				if (node.enabled)
				{
					node.PressConfirm();
				}
			}
		}
	}
	
	public void ConfirmPress()
	{
		foreach (FlowNode node in listeningNodes)
		{
			if (node.enabled)
			{
				node.PressConfirm();
			}
		}
	}

	public void AddListeningNode(FlowNode node)
	{
		if (!listeningNodes.Contains(node))
			listeningNodes.Add(node);
	}

	public void RemoveListeningNode(FlowNode node)
	{
		if (listeningNodes.Contains(node))
			listeningNodes.Remove(node);
	}

	public void StartFlow(bool interruptGameplay)
	{
		if (interruptGameplay && !pauseGameplayForFlow)
		{
			pauseGameplayForFlow = true;
			GameManager.instance.TextInterrupt();
		}
	}

	public void EndFlow()
	{
		if (pauseGameplayForFlow)
		{
			pauseGameplayForFlow = false;
			unpauseGameplay = true;
		}
	}

	public void PrepareNode(FlowNode startNode, bool interruptGameplay)
	{
		toPlayQueue.Enqueue(startNode);
		if (interruptGameplay && !startNode.interruptGameplay && pauseGameplayForFlow)
		{
			pauseGameplayForFlow = false;
			unpauseGameplay = true;
		}
	}
	
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (unpauseGameplay)
		{
			GameManager.instance.ResumeGameplay();
			unpauseGameplay = false;
		}
		
		while (toPlayQueue.Count > 0)
		{
			toPlayQueue.Dequeue().Play();
		}
	}
}
