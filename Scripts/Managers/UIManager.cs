using Godot;
using System;

public partial class UIManager : CanvasLayer
{
	public static UIManager instance;
	Control textPanel;
	RichTextLabel chatText;
	Control joystick;
	Control choicePanel;
	Control skillButton;
	Control skillMenu;
	Control compassContainer;
	FlowTextChoice currentChoiceNode;
	
	const float COMPASS_FADE_IN_TIME = 0.5f;
	const float COMPASS_ACTIVE_TIME = 3.5f;
	const float COMPASS_FADE_OUT_TIME = 5.0f;
	float compassTimer = -1.0f;
	//Timer compassTimer;
	
	[Signal]
	public delegate void TouchEndedEventHandler();
	
	int numUnlockedSkills = 0;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		instance = this;
		textPanel = GetNode("TextPanel") as Control;
		chatText = textPanel.GetNode("ChatText") as RichTextLabel;
		joystick = GetNode("TouchScreenJoystick") as Control;
		skillButton = GetNode("SkillButton") as Control;
		skillMenu = GetNode("SkillPanel") as Control;
		choicePanel = GetNode("ChoicePanel") as Control;
		compassContainer = GetNode("CompassContainer") as Control;
		ProcessMode = Node.ProcessModeEnum.Always;
		
		textPanel.SetVisible(false);
		//DisplayText("Hello worldo!");
		
		//compassTimer = new Timer();
		//AddChild(compassTimer);
		//compassTimer.Timeout += ToggleCompassOff;
		//compassTimer.OneShot = true;
		compassContainer.SetVisible(false);
		compassContainer.SetProcess(false);
		
		if (FlagManager.instance.GetFlag("FIRST_SPELL_UNLOCKED"))
		{
			numUnlockedSkills++;
			CanvasItem button1 = skillMenu.GetNode("Button1Box") as CanvasItem;
			button1.SetVisible(true);
			button1.SetProcess(true);
		}
		else
		{
			CanvasItem button1 = skillMenu.GetNode("Button1Box") as CanvasItem;
			button1.SetVisible(false);
			button1.SetProcess(false);
		}
		if (FlagManager.instance.GetFlag("SECOND_SPELL_UNLOCKED"))
		{
			numUnlockedSkills++;
			CanvasItem button2 = skillMenu.GetNode("Button2Box") as CanvasItem;
			button2.SetVisible(true);
			button2.SetProcess(true);
		}
		else
		{
			CanvasItem button2 = skillMenu.GetNode("Button2Box") as CanvasItem;
			button2.SetVisible(false);
			button2.SetProcess(false);
		}
		if (FlagManager.instance.GetFlag("THIRD_SPELL_UNLOCKED"))
		{
			numUnlockedSkills++;
			CanvasItem button3 = skillMenu.GetNode("Button3Box") as CanvasItem;
			button3.SetVisible(true);
			button3.SetProcess(true);
		}
		else
		{
			CanvasItem button3 = skillMenu.GetNode("Button3Box") as CanvasItem;
			button3.SetVisible(false);
			button3.SetProcess(false);
		}
		if (FlagManager.instance.GetFlag("FOURTH_SPELL_UNLOCKED"))
		{
			numUnlockedSkills++;
			CanvasItem button4 = skillMenu.GetNode("Button4Box") as CanvasItem;
			button4.SetVisible(true);
			button4.SetProcess(true);
		}
		else
		{
			CanvasItem button4 = skillMenu.GetNode("Button4Box") as CanvasItem;
			button4.SetVisible(false);
			button4.SetProcess(false);
		}
		
		if (numUnlockedSkills > 0)
		{
			skillButton.SetVisible(true);
			skillButton.SetProcess(true);
		}
		else
		{
			skillButton.SetVisible(false);
			skillButton.SetProcess(false);
		}
		
		SetSkillSlot(GameManager.instance.GetSelectedSkill());
	}
	
	public override void _Process(double delta)
	{
		if (compassTimer >= 0.0f)
		{
			compassTimer += (float)delta;
			if (compassTimer > COMPASS_FADE_OUT_TIME)
			{
				ToggleCompassOff();
				compassTimer = -1.0f;
			}
			else if (compassTimer > COMPASS_ACTIVE_TIME)
			{
				float newAlpha = (COMPASS_FADE_OUT_TIME - compassTimer) / (COMPASS_FADE_OUT_TIME - COMPASS_ACTIVE_TIME);
				compassContainer.Modulate = new Color(compassContainer.Modulate, newAlpha);
			}
			else if (compassTimer > COMPASS_FADE_IN_TIME)
			{
				if (compassContainer.Modulate.A != 1f)
				{
					compassContainer.Modulate = new Color(compassContainer.Modulate, 1f);
				}
			}
			else
			{
				float newAlpha = 1.0f - (COMPASS_FADE_IN_TIME - compassTimer) / (COMPASS_FADE_IN_TIME);
				compassContainer.Modulate = new Color(compassContainer.Modulate, newAlpha);
			}
		}
	}
	
	public override void _Input(InputEvent @event)
	{
		// clean this up, we should probably use some kind of InputManager after all
		if (@event is InputEventScreenTouch eventTouch)
		{
			if (GameManager.instance.gameMode == GameManager.GameMode.MODE_DIALOG && eventTouch.Pressed && textPanel.IsVisible())
			{
				FlowManager.instance.ConfirmPress();
			}
			else if (!eventTouch.Pressed)
			{
				EmitSignal(SignalName.TouchEnded);
			}
		}
	}

	public void DisplayText(string text)
	{
		chatText.Text = text;
		if (!textPanel.IsVisible())
		{
			textPanel.SetVisible(true);
			joystick.SetVisible(false);
			joystick.SetProcess(false);
			if (skillButton != null)
			{
				skillButton.SetVisible(false);
				skillButton.SetProcess(false);
			}
		}
		GetTree().Paused = true;
	}

	public void HideText()
	{
		chatText.Text = "";
		textPanel.SetVisible(false);
		joystick.SetVisible(true);
		joystick.SetProcess(true);
		
		if (skillButton != null && numUnlockedSkills > 0)
		{
			skillButton.SetVisible(true);
			skillButton.SetProcess(true);
		}
		GetTree().Paused = false;
	}
	
	public void DisplayChoice(FlowTextChoice choiceNode)
	{
		if (choicePanel == null)
			return;
		
		currentChoiceNode = choiceNode;
		
		if (currentChoiceNode.queryText != "")
		{
			chatText.Text = currentChoiceNode.queryText;
			if (!textPanel.IsVisible())
			{
				textPanel.SetVisible(true);
			}
		}
		
		DiscconectChoiceSignals();
		
		int i = 0;
		foreach (Button button in choicePanel.GetChildren())
		{
			if (i < currentChoiceNode.choiceStrings.Count)
			{
				button.Text = currentChoiceNode.choiceStrings[i];
				button.SetVisible(true);
				int choiceNum = i;
				//button.Connect(Button.SignalName.Pressed, Callable.From(OnButtonPressed), (uint)GodotObject.ConnectFlags.OneShot);
				button.Pressed += () =>
				{
					//GD.Print("I've made my choice: " + choiceNum);
					currentChoiceNode.ConfirmChoice(choiceNum);
					choicePanel.SetVisible(false);
					HideText();
				};
			}
			else
			{
				button.SetVisible(false);
			}
			i++;
		}
		choicePanel.SetVisible(true);
		
		joystick.SetVisible(false);
		joystick.SetProcess(false);
		
		if (skillButton != null)
		{
			skillButton.SetVisible(false);
			skillButton.SetProcess(false);
		}
		GetTree().Paused = true;
	}
	
	void DiscconectChoiceSignals()
	{
		foreach (Button button in choicePanel.GetChildren())
		{
			var conns = button.GetSignalConnectionList(Button.SignalName.Pressed);
			foreach(var connection in conns)
			{
				button.Disconnect(((Signal)connection["signal"]).Name, (Callable)connection["callable"]);
			}
		}
	}
	
	public void DisplaySkillMenu()
	{
		if (!skillMenu.IsVisible())
		{
			skillMenu.SetVisible(true);
			skillMenu.SetProcess(true);
			
			joystick.SetVisible(false);
			joystick.SetProcess(false);
			if (skillButton != null)
			{
				skillButton.SetVisible(false);
				skillButton.SetProcess(false);
			}
		}
		GetTree().Paused = true;
	}
	
	public void CloseSkillMenu()
	{
		skillMenu.SetVisible(false);
		skillMenu.SetProcess(false);
		
		joystick.SetVisible(true);
		joystick.SetProcess(true);
		
		if (skillButton != null && numUnlockedSkills > 0)
		{
			skillButton.SetVisible(true);
			skillButton.SetProcess(true);
		}
		GetTree().Paused = false;
	}
	
	public void SetSkillSlot(GameManager.SkillsEnum newSkill, int skillSlot = 1)
	{
		RichTextLabel buttonText = skillButton.GetNode("SkillButtonText") as RichTextLabel;
		
		switch (newSkill)
		{
			case GameManager.SkillsEnum.SPELL_1:
				skillButton.SelfModulate = Colors.Blue;
				buttonText.Text = "Detect";
				break;
			case GameManager.SkillsEnum.SPELL_2:
				skillButton.SelfModulate = Colors.Yellow;
				buttonText.Text = "Dispel";
				break;
			case GameManager.SkillsEnum.SPELL_3:
				skillButton.SelfModulate = Colors.Red;
				buttonText.Text = "Exorcise";
				break;
			case GameManager.SkillsEnum.SPELL_4:
				skillButton.SelfModulate = Colors.Green;
				buttonText.Text = "Guidance";
				break;
		}
	}
	
	public void OnSkillButton1Pressed()
	{
		GameManager.instance.SetSelectableSkill(GameManager.SkillsEnum.SPELL_1, 1, true);
	}
	
	public void OnSkillButton2Pressed()
	{
		GameManager.instance.SetSelectableSkill(GameManager.SkillsEnum.SPELL_2, 1, true);
	}
	
	public void OnSkillButton3Pressed()
	{
		GameManager.instance.SetSelectableSkill(GameManager.SkillsEnum.SPELL_3, 1, true);
	}
	
	public void OnSkillButton4Pressed()
	{
		GameManager.instance.SetSelectableSkill(GameManager.SkillsEnum.SPELL_4, 1, true);
	}
	
	public void ToggleCompassOn()
	{
		compassContainer.SetVisible(true);
		compassContainer.SetProcess(true);
		compassContainer.Modulate = new Color(compassContainer.Modulate, 0.0f);
		if (compassTimer  < 0)
		{
			compassTimer = 0f;
		}
		else if (compassTimer > COMPASS_FADE_IN_TIME)
		{
			compassTimer = COMPASS_FADE_IN_TIME;
		}
		//compassTimer.Start(COMPASS_ACTIVE_TIME);
	}
	
	public void ToggleCompassOff()
	{
		compassContainer.SetVisible(false);
		compassContainer.SetProcess(false);
		compassContainer.Modulate = new Color(compassContainer.Modulate, 1.0f);
	}
	
	public void UnlockSkill(GameManager.SkillsEnum unlockSkill)
	{
		bool isFirstUnlock = (numUnlockedSkills == 0);
		
		switch(unlockSkill)
		{
			case GameManager.SkillsEnum.SPELL_1:
				numUnlockedSkills++;
				CanvasItem button1 = skillMenu.GetNode("Button1Box") as CanvasItem;
				button1.SetVisible(true);
				button1.SetProcess(true);
				break;
			case GameManager.SkillsEnum.SPELL_2:
				numUnlockedSkills++;
				CanvasItem button2 = skillMenu.GetNode("Button2Box") as CanvasItem;
				button2.SetVisible(true);
				button2.SetProcess(true);
				break;
			case GameManager.SkillsEnum.SPELL_3:
				numUnlockedSkills++;
				CanvasItem button3 = skillMenu.GetNode("Button3Box") as CanvasItem;
				button3.SetVisible(true);
				button3.SetProcess(true);
				break;
			case GameManager.SkillsEnum.SPELL_4:
				numUnlockedSkills++;
				CanvasItem button4 = skillMenu.GetNode("Button4Box") as CanvasItem;
				button4.SetVisible(true);
				button4.SetProcess(true);
				break;
		}
		
		if (isFirstUnlock)
		{
			skillButton.SetVisible(true);
			skillButton.SetProcess(true);
			SetSkillSlot(unlockSkill);
		}
	}
}
