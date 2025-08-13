using Godot;
using System;

public partial class FlowTextChoice : FlowNode
{
	[Export]
	public Godot.Collections.Array<string> choiceStrings;
	[Export]
	public Godot.Collections.Array<FlowNode> branchNodes;
	[Export]
	public string queryText;

	public override void Play()
	{
		base.Play();
		UIManager.instance.DisplayChoice(this);
	}
	
	public void ConfirmChoice(int choiceNum)
	{
		nextNode = branchNodes[choiceNum];
		End();
	}
}
