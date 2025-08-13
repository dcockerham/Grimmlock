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
	FlowTextChoice currentChoiceNode;
	
	[Signal]
	public delegate void TouchEndedEventHandler();
	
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
		ProcessMode = Node.ProcessModeEnum.Always;
		
		textPanel.SetVisible(false);
		//DisplayText("Hello worldo!");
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
		
		if (skillButton != null)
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
		
		if (skillButton != null)
		{
			skillButton.SetVisible(true);
			skillButton.SetProcess(true);
		}
		GetTree().Paused = false;
	}
	
	public void SetSkillSlot(GameManager.SkillsEnum newSkill, int skillSlot = 1)
	{
		switch (newSkill)
		{
			case GameManager.SkillsEnum.SPELL_1:
				skillButton.SelfModulate = Colors.Green;
				break;
			case GameManager.SkillsEnum.SPELL_2:
				skillButton.SelfModulate = Colors.Red;
				break;
			case GameManager.SkillsEnum.SPELL_3:
				skillButton.SelfModulate = Colors.Blue;
				break;
			case GameManager.SkillsEnum.SPELL_4:
				skillButton.SelfModulate = Colors.Yellow;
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
}
