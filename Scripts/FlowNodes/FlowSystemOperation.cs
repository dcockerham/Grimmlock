using Godot;
using System;

public partial class FlowSystemOperation : FlowNode
{
	public enum SystemOperation
	{
		SAVE_DATA,
		LOAD_DATA,
		CLEAR_DATA,
		QUIT,
	}
	[Export]
	SystemOperation sysOp;
	
	public override void Play()
	{
		switch (sysOp)
		{
			case SystemOperation.SAVE_DATA:
				GameManager.instance.SaveGame();
				break;
			case SystemOperation.LOAD_DATA:
				GameManager.instance.LoadGame();
				break;
			case SystemOperation.CLEAR_DATA:
				GameManager.instance.ClearData();
				break;
			case SystemOperation.QUIT:
				GameManager.instance.Quit();
				break;
		}
		
		base.Play();
		End();
	}
}
