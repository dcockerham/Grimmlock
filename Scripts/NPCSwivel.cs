using Godot;
using System;

public partial class NPCSwivel : AnimatedSprite2D
{
	[Export]
	public FlowNode interactFlow;
	
	[Export]
	Node2D flagIcon = null;
	bool isPlayerInZone = false;
	bool waitToUnhide = false;
	
	[Export]
	bool trackActively = false;
	Node2D trackedItem = null;
	int lastDirection;
	
	bool enabled = true;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		ProcessMode = Node.ProcessModeEnum.Pausable;
		
		if (flagIcon != null)
		{
			flagIcon.SetVisible(isPlayerInZone);
			GameManager.instance.GameModeChanged += OnGameModeChanged;
		}
	}
	
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (trackActively && isPlayerInZone && trackedItem != null)
		{
			Vector2 direction = trackedItem.Position - this.Position;
			UpdateDirection(direction);
		}
	}
	
	public void UpdateDirection(Vector2 direction)
	{
		int dirIndex = lastDirection;
		float angle = direction.Normalized().Angle() * -180 / Mathf.Pi - 67.5f;
		if (angle < 0)
		{
			angle += 360;
		}
		dirIndex = Mathf.FloorToInt(angle / 45);
		
		if (dirIndex != lastDirection)
		{
			switch (dirIndex)
			{
				case 0: //north
					this.FlipH = false;
					this.Play("stand_N");
					break;
				case 1: //northwest
					this.FlipH = false;
					this.Play("stand_NW");
					break;
				case 2: //west
					this.FlipH = false;
					this.Play("stand_W");
					break;
				case 3: //southwest
					this.FlipH = false;
					this.Play("stand_SW");
					break;
				case 4: //south
					this.FlipH = false;
					this.Play("stand_S");
					break;
				case 5: //southeast
					this.FlipH = false;
					this.Play("stand_SE");
					break;
				case 6: //east
					this.FlipH = false;
					this.Play("stand_E");
					break;
				case 7: //northeast
					this.FlipH = false;
					this.Play("stand_NE");
					break;
			}
			lastDirection = dirIndex;
		}
	}

	// signal method connected to body_entered()
	void OnBodyEntered(Node2D body)
	{
		if (enabled && body.IsInGroup("player"))
		{
			isPlayerInZone = true;
			trackedItem = body;
			if (flagIcon != null)
			{
				flagIcon.SetVisible(true);
			}
		}
	}
	
	// signal method connected to body_exited()
	void OnBodyExited(Node2D body)
	{
		if (body.IsInGroup("player"))
		{
			isPlayerInZone = false;
			trackedItem = null;
			if (flagIcon != null)
			{
				flagIcon.SetVisible(false);
			}
		}
	}
	
	// signal method connected to input_event()
	void OnInputEvent(Node viewport, InputEvent @event, int shape)
	{
		if (enabled 
			&& isPlayerInZone
			&& GameManager.instance.gameMode == GameManager.GameMode.MODE_GAMEPLAY 
			&& @event is InputEventScreenTouch eventTouch
			&& eventTouch.Pressed)
		{
			Vector2 direction = trackedItem.Position - this.Position;
			UpdateDirection(direction);
			FlowManager.instance.PrepareNode(interactFlow, interactFlow.interruptGameplay);
		}
	}
	
	void OnGameModeChanged(GameManager.GameMode oldMode, GameManager.GameMode newMode)
	{
		if (isPlayerInZone)
		{
			if (newMode == GameManager.GameMode.MODE_GAMEPLAY)
			{
				enabled = false;
				flagIcon.SetVisible(true);
				UIManager.instance.TouchEnded += OnTouchEnded;
			}
			else
			{
				flagIcon.SetVisible(false);
			}
		}
	}
	
	void OnTouchEnded()
	{
		UIManager.instance.TouchEnded -= OnTouchEnded;
		enabled = true;
	}
}
