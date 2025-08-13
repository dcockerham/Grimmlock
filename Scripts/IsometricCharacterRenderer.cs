using Godot;
using System;

public partial class IsometricCharacterRenderer : CharacterBody2D
{
	//public static readonly string[] runDirections = { "run_N", "run_NW", "Run W", "Run SW", "Run S", "Run SE", "Run E", "Run NE" };
	private AnimatedSprite2D animatedSprite;
	int lastDirection;
	
	[Export]
	public float speed = 300.0f;
	
	public override void _Ready()
	{
		ProcessMode = Node.ProcessModeEnum.Pausable;
		animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
	}
	
	public override void _Process(double delta)
	{
		Vector2 direction = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
		int dirIndex = lastDirection;
		
		if (direction.LengthSquared() < 0.001f)
		{
			dirIndex += 8;
		}
		else
		{
			float angle = direction.Normalized().Angle() * -180 / Mathf.Pi - 67.5f;
			if (angle < 0)
			{
				angle += 360;
			}
			dirIndex = Mathf.FloorToInt(angle / 45);
		}
		
		if (dirIndex != lastDirection)
		{
			switch (dirIndex)
			{
				case 0: //north
					animatedSprite.FlipH = false;
					animatedSprite.Play("run_N");
					break;
				case 1: //northwest
					animatedSprite.FlipH = true;
					animatedSprite.Play("run_NE");
					break;
				case 2: //west
					animatedSprite.FlipH = true;
					animatedSprite.Play("run_E");
					break;
				case 3: //southwest
					animatedSprite.FlipH = true;
					animatedSprite.Play("run_SE");
					break;
				case 4: //south
					animatedSprite.FlipH = false;
					animatedSprite.Play("run_S");
					break;
				case 5: //southeast
					animatedSprite.FlipH = false;
					animatedSprite.Play("run_SE");
					break;
				case 6: //east
					animatedSprite.FlipH = false;
					animatedSprite.Play("run_E");
					break;
				case 7: //northeast
					animatedSprite.FlipH = false;
					animatedSprite.Play("run_NE");
					break;
				
				case 8: //north
					animatedSprite.FlipH = false;
					animatedSprite.Play("stand_N");
					break;
				case 9: //northwest
					animatedSprite.FlipH = false;
					animatedSprite.Play("stand_NW");
					break;
				case 10: //west
					animatedSprite.FlipH = false;
					animatedSprite.Play("stand_W");
					break;
				case 11: //southwest
					animatedSprite.FlipH = false;
					animatedSprite.Play("stand_SW");
					break;
				case 12: //south
					animatedSprite.FlipH = false;
					animatedSprite.Play("stand_S");
					break;
				case 13: //southeast
					animatedSprite.FlipH = false;
					animatedSprite.Play("stand_SE");
					break;
				case 14: //east
					animatedSprite.FlipH = false;
					animatedSprite.Play("stand_E");
					break;
				case 15: //northeast
					animatedSprite.FlipH = false;
					animatedSprite.Play("stand_NE");
					break;
			}
			lastDirection = dirIndex;
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		if (GameManager.instance.gameMode == GameManager.GameMode.MODE_GAMEPLAY)
		{
			Velocity = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down") * speed;
			
			MoveAndSlide();
		}
	}
}
