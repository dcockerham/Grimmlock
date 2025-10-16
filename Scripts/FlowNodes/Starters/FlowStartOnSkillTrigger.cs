using Godot;
using System;

public partial class FlowStartOnSkillTrigger : FlowNode
{
	[Export]
	bool triggerOnlyWithinRange = true;
	[Export]
	GameManager.SkillsEnum skillTriggerId;
	bool isPlayerInZone = false;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		base._Ready();
		if (!triggerOnlyWithinRange)
		{
			GameManager.instance.SkillTriggered += OnSkillTriggered;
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
		if (this.enabled && triggerOnlyWithinRange && body.IsInGroup("player"))
		{
			isPlayerInZone = true;
			GameManager.instance.SkillTriggered += OnSkillTriggered;
		}
	}
	
	// signal method connected to body_exited()
	void OnBodyExited(Node2D body)
	{
		if (triggerOnlyWithinRange && body.IsInGroup("player"))
		{
			isPlayerInZone = false;
			GameManager.instance.SkillTriggered -= OnSkillTriggered;
		}
	}
	
	// signal method
	void OnSkillTriggered(GameManager.SkillsEnum skillId)
	{
		if (this.enabled 
			&& (isPlayerInZone || !triggerOnlyWithinRange)
			&& GameManager.instance.gameMode == GameManager.GameMode.MODE_GAMEPLAY 
			&& skillId == skillTriggerId)
		{
			Play();
		}
	}
	
	void OnGameModeChanged(GameManager.GameMode oldMode, GameManager.GameMode newMode)
	{
		if (isPlayerInZone || !triggerOnlyWithinRange)
		{
			if (newMode == GameManager.GameMode.MODE_GAMEPLAY)
			{
				enabled = false;
				UIManager.instance.TouchEnded += OnTouchEnded;
			}
		}
	}
	
	void OnTouchEnded()
	{
		UIManager.instance.TouchEnded -= OnTouchEnded;
		enabled = true;
	}
}
