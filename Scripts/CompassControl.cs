using Godot;
using System;

public partial class CompassControl : Control
{
	Node2D player;
	Vector2 mousePos;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		player = GetTree().GetNodesInGroup("player")[^1] as Node2D;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		//Vector2 mousePosition = GetViewport().GetMousePosition();
		//if (mousePosition != mousePos)
		//{
			//mousePos = mousePosition;
			QueueRedraw();
		//}
	}
	
	public override void _Draw()
	{
		DrawCircle(Vector2.Zero, 75, Colors.White);
		if (CompassTarget.targets.Count != 0)
		{
			foreach (CompassTarget target in CompassTarget.targets)
			{
				//GD.Print("Target found, position: " + Position + ", target position: " + target.Position);
				//DrawLine(Vector2.Zero, mousePos - Position, Colors.Red, 5);
				//DrawArc(Vector2.Zero, 50, -90 * Mathf.Pi/180, 135 * Mathf.Pi/180, 50, Colors.Green, 50, false);
				
				float distance = (target.GlobalPosition - player.GlobalPosition).Length();
				Vector2 direction = (target.GlobalPosition - player.GlobalPosition).Normalized();
				
				float maxDistance = 20f; // maybe reconsider where this hard value is declared, but it's only a fallback anyway
				float closeDistance = 0f;
				float minWidth = 5f;
				float maxWidth = 120f;
				
				if (target.detectionRange >= 0 && distance > target.detectionRange)
				{
					// we're outside of detection range, so skip displaying this one!
					continue;
				}
				Color setColor = target.targetColor;
				maxDistance = target.detectionRange;
				closeDistance = target.detectionCloseRange;
				minWidth = target.minWidth;
				maxWidth = target.maxWidth;
				
				float arcWidth = Mathf.Max(minWidth, maxWidth - maxWidth * Mathf.Min(1f, (distance - closeDistance) / (maxDistance - closeDistance))) * Mathf.Pi/180;
				float centerAngle = direction.Angle();//Mathf.Atan2(direction.Y, direction.X) * 180.0f / Mathf.Pi;
				float startAngle = centerAngle - (arcWidth * 0.5f);
				float endAngle = centerAngle + (arcWidth * 0.5f);
				int segments = Mathf.Max((int)(arcWidth * 50/Mathf.Pi), 2);

				//GD.Print("startAngle: " + startAngle * 180 / Mathf.Pi + ", endAngle: " + endAngle * 180 / Mathf.Pi + 
						//", direction: " + direction + ", distance: " + distance + ", arcWidth: " + arcWidth * 180/Mathf.Pi);
				//GD.Print("segments: " + arcWidth * 50/Mathf.Pi);
				DrawArc(Vector2.Zero, 50, startAngle, endAngle, segments, setColor, 50, false);
				//DrawArc(center, radius, startAngle, endAngle, Segments, Color, Width, AntiAliasing);
			}
		}
		DrawCircle(Vector2.Zero, 75, Colors.Gold, false, 5);
	}
}
