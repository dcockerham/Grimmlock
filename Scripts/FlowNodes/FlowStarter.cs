using Godot;
using System;

public partial class FlowStarter : FlowNode
{
	public enum TriggerMethod
	{
		START,
		COLLECT,
		PRESS,
		APPROACH,
	}
	[Export]
	TriggerMethod activationTrigger;
	
	[Export]
	Node2D flagIcon = null;
	bool isPlayerInZone = false;
	bool waitToUnhide = false;
	static public int activeTriggerables;
	
	[Export]
	public string hintCategory;
	[Export]
	public int hintsToActivate;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		base._Ready();
		FlowManager.instance.AddListeningNode(this);
		
		if (activationTrigger == TriggerMethod.START && this.enabled)
		{
			Play();
		}
		
		if (activationTrigger == TriggerMethod.COLLECT)
		{
			
		}
		
		if (flagIcon != null)
		{
			flagIcon.SetVisible(isPlayerInZone);
			GameManager.instance.GameModeChanged += OnGameModeChanged;
		}
	}
	
	public override void Play()
	{
		base.Play();
		End();
	}
	
	// signal method connected to body_entered()
	void OnBodyEntered(Node2D body)
	{
		if (this.enabled && body.IsInGroup("player"))
		{
			if (activationTrigger == TriggerMethod.PRESS)
			{
				isPlayerInZone = true;
				if (flagIcon != null)
				{
					flagIcon.SetVisible(true);
				}
			}
			else if (activationTrigger == TriggerMethod.APPROACH)
			{
				Play();
			}
		}
	}
	
	// signal method connected to body_exited()
	void OnBodyExited(Node2D body)
	{
		if (activationTrigger == TriggerMethod.PRESS && body.IsInGroup("player"))
		{
			isPlayerInZone = false;
			if (flagIcon != null)
			{
				flagIcon.SetVisible(false);
			}
		}
	}
	
	// signal method connected to input_event()
	void OnInputEvent(Node viewport, InputEvent @event, int shape)
	{
		if (this.enabled 
			&& isPlayerInZone
			&& GameManager.instance.gameMode == GameManager.GameMode.MODE_GAMEPLAY 
			&& @event is InputEventScreenTouch eventTouch
			&& eventTouch.Pressed)
		{
			Play();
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
