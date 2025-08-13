using Godot;
using System;

public partial class TapCounter : RichTextLabel
{
	int tapCount = 0;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GetNode<SignalManager>("/root/SignalManager").ButtonTapped += OnButtonTapped;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	
	private void OnButtonTapped()
	{
		tapCount++;
		Text = tapCount + " taps";
	}
}
