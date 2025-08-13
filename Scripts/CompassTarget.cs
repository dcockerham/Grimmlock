using Godot;
using System;

public partial class CompassTarget : Node2D
{
	[Export]
	public string categoryId;
	[Export]
	public Color targetColor = Colors.Transparent;

	[Export]
	public float detectionRange = 20f;
	[Export]
	public float detectionCloseRange = 0f;
	[Export]
	public float minWidth = 5f;
	[Export]
	public float maxWidth = 120f;

	//[Export]
	//public int hintsNeeded = 0;
	//[Export]
	//public bool collectForHint = false;
	//[Export]
	//public bool deleteWhenCollected = false;
	//[Export]
	//public bool hideUntilHinted = true;
	
	[Export]
	public bool startDisabled = false;

	bool isHidden = false;
	
	public static Godot.Collections.Array<CompassTarget> targets = [];
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if (!startDisabled)
		{
			EnableTarget();
		}
	}
	
	public void EnableTarget()
	{	
		targets.Add(this);
	}
	
	public void DisableTarget()
	{
		targets.Remove(this);
	}
}
