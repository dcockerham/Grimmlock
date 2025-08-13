using Godot;
using System;

public partial class FlowText : FlowNode
{
	[Export]
	public Godot.Collections.Array<string> loadedStrings;
	public int currentStringNum;
	[Export]
	public bool pressToAdvance = true;
	[Export]
	public double timeToAdvance = 0;
	protected double advanceTimer;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		base._Ready();
		FlowManager.instance.AddListeningNode(this);
		currentStringNum = 0;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (isFlowing && !pressToAdvance)
		{
			if (advanceTimer < timeToAdvance)
			{
				advanceTimer += delta;
			}
			else
			{
				if (++currentStringNum < loadedStrings.Count)
				{
					UIManager.instance.DisplayText(loadedStrings[currentStringNum]);
					advanceTimer = 0f;
				}
				else
				{
					// Reset the string index so this text can be reloaded
					currentStringNum = 0;
					// Call the next FlowNode and quit the text box
					End();
				}
			}
		}
	}
	
	public override void Play()
	{
		base.Play();
		ActivateText();
	}

	public override void End()
	{
		base.End();
		ActivateText(false);
	}
	
	public void ActivateText(bool activate = true)
	{
		if (activate)
		{
			if (currentStringNum < loadedStrings.Count)
			{
				UIManager.instance.DisplayText(loadedStrings[currentStringNum]);
				advanceTimer = 0f;
			}
			else
			{
				// Reset the string index so this text can be reloaded
				currentStringNum = 0;
				// Call the next FlowNode and quit the text box
				End();
			}
		}
		else
		{
			UIManager.instance.HideText();
		}
	}
	
	public override void PressConfirm()
	{
		// Advance an active textbox
		if (isFlowing && pressToAdvance)
		{
			if (++currentStringNum < loadedStrings.Count)
			{
				UIManager.instance.DisplayText(loadedStrings[currentStringNum]);
			}
			else
			{
				// Reset the string index so this text can be reloaded
				currentStringNum = 0;
				// Call the next FlowNode and quit the text box
				End();
			}
		}
	}
}
