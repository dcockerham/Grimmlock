using Godot;
using System;

public partial class SkillButton : Control
{
	const float LONG_PRESS_TIME = 0.5f;
	Timer longPressTimer;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		this.GuiInput += OnInputEvent;
		
		longPressTimer = new Timer();
		AddChild(longPressTimer);
		longPressTimer.Timeout += OnLongPressed;
		longPressTimer.OneShot = true;
	}
	
	public void OnInputEvent(InputEvent @event)
	{
		if (@event is InputEventScreenTouch eventTouch)
		{
			if (eventTouch.Pressed)
			{
				longPressTimer.Start(LONG_PRESS_TIME);
			}
			else
			{
				if (!longPressTimer.IsStopped())
				{
					longPressTimer.Stop();
					// use skill
					GameManager.SkillsEnum selectedSkill = GameManager.instance.GetSelectedSkill();
					GameManager.instance.EmitSkillTrigger(selectedSkill);
					switch (selectedSkill)
					{
						case GameManager.SkillsEnum.SPELL_1:
							GD.Print("Casting spell 1!");
							UIManager.instance.ToggleCompassOn();
							break;
						case GameManager.SkillsEnum.SPELL_2:
							GD.Print("Casting spell 2!");
							break;
						case GameManager.SkillsEnum.SPELL_3:
							GD.Print("Casting spell 3!");
							break;
						case GameManager.SkillsEnum.SPELL_4:
							GD.Print("Casting spell 4!");
							break;
					}
				}
			}
		}
	}
	
	protected void OnLongPressed()
	{
		// open skill menu
		GameManager.instance.OpenSkillMenu();
	}
}
