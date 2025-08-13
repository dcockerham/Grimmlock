using Godot;
using System;

public partial class TapTestButton : Button
{
	[Export]
	public Godot.Collections.Array<Texture2D> textures { get; set; }
	
	int textureIndex = 0;
	static int tapCount = 0;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	
	private void OnButtonPressed()
	{
		textureIndex++;
		tapCount++;
		if (textureIndex >= textures.Count)
		{
			textureIndex = 0;
		}
		Icon = textures[textureIndex];
		
		GetNode<SignalManager>("/root/SignalManager").EmitSignal(SignalManager.SignalName.ButtonTapped);
		//GetNode<RichTextLabel>("TapCounter").Text = tapCount + " taps";
	}
	
	
}
