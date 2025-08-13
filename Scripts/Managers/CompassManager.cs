using Godot;
using System;
using Godot.Collections;

public partial class CompassManager : Node
{
	public static CompassManager instance;
	
	private Dictionary categoryMap = new Dictionary();
	
	[Signal]
	public delegate void HintCountedEventHandler(string categoryId, int hintCount);
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		instance = this;
	}

	public void UpdateHint(string categoryId, int value)
	{
		if (categoryMap.ContainsKey(categoryId))
		{
			categoryMap[categoryId] = (int)categoryMap[categoryId] + value;
		}
		else
		{
			categoryMap[categoryId] = value;
		}
		//GD.Print("Updating hint \"" + categoryId + "\", new value: " + (int)categoryMap[categoryId]);
		EmitSignal(SignalName.HintCounted, categoryId, (int)categoryMap[categoryId]);
	}
	
	public int GetHintCount(string categoryId)
	{
		if (categoryMap.ContainsKey(categoryId))
		{
			return (int)categoryMap[categoryId];
		}
		else
		{
			GD.Print("Error: Could not find category id \"" + categoryId + "\" in CompassManager");
			return 0;
		}
	}
	
	public Godot.Collections.Dictionary Save()
	{
		return categoryMap;
	}
}
