using Godot;
using System;

public partial class GameManager : Node
{
	public static GameManager instance { get; private set; }
	
	public enum GameMode
	{
		MODE_DISABLED,
		MODE_GAMEPLAY,
		MODE_MENU,
		MODE_DIALOG,
	}
	public GameMode gameMode = GameManager.GameMode.MODE_GAMEPLAY;
	
	[Signal]
	public delegate void GameModeChangedEventHandler(GameMode oldMode, GameMode newMode);

	public Node2D player;
	public FlowManager flowManager;
	protected Node inputManager;
	
	protected Vector2 checkpointPosition;
	
	public enum SkillsEnum
	{
		SPELL_1, // compass spell
		SPELL_2, //  
		SPELL_3, // 
		SPELL_4, // 
	}
	
	protected SkillsEnum skillSlot1;
	
	[Signal]
	public delegate void SkillTriggeredEventHandler(SkillsEnum skillId);

	//public float lowBoundary;
	//public float highBoundary;
	//public float leftBoundary;
	//public float rightBoundary;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		instance = this;
		inputManager = GetNode("InputManager");
		flowManager = GetNode("FlowManager") as FlowManager;
		player = GetTree().GetNodesInGroup("player")[0] as Node2D;
		checkpointPosition = player.GetPosition();
		LoadGame();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		DistributeInput();
	}


	public void TextInterrupt()
	{
		ChangeGameMode(GameMode.MODE_DIALOG);
	}

	public void OpenMenu(bool forceOpen = false)
	{
		if (gameMode == GameMode.MODE_GAMEPLAY || forceOpen)
		{
			ChangeGameMode(GameMode.MODE_MENU);
		}
	}
	
	public void OpenSkillMenu()
	{
		ChangeGameMode(GameMode.MODE_MENU);
		UIManager.instance.DisplaySkillMenu();
	}

	public void ResumeGameplay()
	{
		ChangeGameMode(GameMode.MODE_GAMEPLAY);
	}
	
	public void SetSelectableSkill(SkillsEnum setSkill, int skillSlot = 1, bool closeMenu = true)
	{
		if (skillSlot == 1)
		{
			skillSlot1 = setSkill;
			UIManager.instance.SetSkillSlot(setSkill, skillSlot);
		}
		if (closeMenu)
		{
			UIManager.instance.CloseSkillMenu();
			ChangeGameMode(GameMode.MODE_GAMEPLAY);
		}
	}
	
	public SkillsEnum GetSelectedSkill(int skillSlot = 1)
	{
		if (skillSlot == 1)
		{
			return skillSlot1;
		}
		
		return 0;
	}

	private void ChangeGameMode(GameMode newMode)
	{
		if (gameMode == newMode)
			return;
		
		GameMode oldMode = gameMode;
		gameMode = newMode;
		EmitSignal(SignalName.GameModeChanged, (int)oldMode, (int)gameMode);

		//OnScreenStick stickControl = GameObject.FindFirstObjectByType<OnScreenStick>();
		//if (stickControl != null)
		//{
			//if (gameMode == GameMode.MODE_GAMEPLAY)
			//{
				//stickControl.movementRange = 50;
			//}
			//else
			//{
				//stickControl.movementRange = 0;
			//}
		//}
	}


	protected void DistributeInput()
	{
		//List<bool> inputActionList = new List<bool>();
		//List<float> inputAxisList = new List<float>();
//
		//foreach (InputManager.ControlAction action in System.Enum.GetValues(typeof(InputManager.ControlAction)))
		//{
			//bool inputVal = false;
//
			//switch (action)
			//{
				//case InputManager.ControlAction.ACTION_CONFIRM:
					//inputVal = inputManager.CheckActionDown(action);
					//break;
				//default:
					//break;
			//}
//
			//inputActionList.Add(inputVal);
		//}
//
		//foreach (InputManager.ControlAxis axis in System.Enum.GetValues(typeof(InputManager.ControlAxis)))
		//{
			//float inputVal = 0.0f;
//
			//switch (axis)
			//{
				//case InputManager.ControlAxis.AXIS_HORIZONTAL:
				//case InputManager.ControlAxis.AXIS_VERTICAL:
					//inputVal = inputManager.CheckAxis(axis);
					//break;
				//default:
					//break;
			//}
//
			//inputAxisList.Add(inputVal);
		//}
//
		//switch (gameMode)
		//{
			//case GameMode.MODE_DISABLED:
				//break;
			//case GameMode.MODE_GAMEPLAY:
				//player.HandlePlayerInput(inputActionList, inputAxisList);
				//flowManager.HandleFlowInput(inputActionList);
				//break;
			//case GameMode.MODE_MENU:
				//break;
			//case GameMode.MODE_DIALOG:
				//flowManager.HandleFlowInput(inputActionList);
				//break;
			//default:
				//break;
		//}
	}
	
	
	public void EmitSkillTrigger(SkillsEnum skillId)
	{
		EmitSignal(SignalName.SkillTriggered, (int)skillId);
	}
	
	
	public void SaveGame()
	{
		using var saveFile = FileAccess.Open("user://savegame.save", FileAccess.ModeFlags.Write);
		
		var nodeData = FlagManager.instance.Save();
		var jsonString = Json.Stringify(nodeData);
		saveFile.StoreLine(jsonString);
		
		jsonString = Json.Stringify(checkpointPosition);
		saveFile.StoreLine(jsonString);
		jsonString = Json.Stringify((int)skillSlot1);
		saveFile.StoreLine(jsonString);
	}
	
	public void LoadGame()
	{
		if (!FileAccess.FileExists("user://savegame.save"))
		{
			return; // Error! We don't have a save to load.
		}
		using var saveFile = FileAccess.Open("user://savegame.save", FileAccess.ModeFlags.Read);
		
		var jsonString = saveFile.GetLine();
		var json = new Json();
		var parseResult = json.Parse(jsonString);
		if (parseResult != Error.Ok)
		{
			GD.Print($"JSON Parse Error: {json.GetErrorMessage()} in {jsonString} at line {json.GetErrorLine()}");
			return;
		}

		// Get the data from the JSON object.
		//var nodeData = new Godot.Collections.Dictionary((Godot.Collections.Dictionary)json.Data);
		FlagManager.instance.Load((Godot.Collections.Dictionary)json.Data);
		
		jsonString = saveFile.GetLine();
		json = new Json();
		parseResult = json.Parse(jsonString);
		if (parseResult != Error.Ok)
		{
			GD.Print($"JSON Parse Error: {json.GetErrorMessage()} in {jsonString} at line {json.GetErrorLine()}");
			return;
		}
		checkpointPosition = (Vector2)json.Data;
		
		jsonString = saveFile.GetLine();
		json = new Json();
		parseResult = json.Parse(jsonString);
		if (parseResult != Error.Ok)
		{
			GD.Print($"JSON Parse Error: {json.GetErrorMessage()} in {jsonString} at line {json.GetErrorLine()}");
			return;
		}
		SetSelectableSkill((SkillsEnum)(int)json.Data, 1, false);
	}
	
	public void ClearData()
	{
		using var dir = DirAccess.Open("user://");
		if (dir != null)
		{
			if (dir.FileExists("savegame.save"))
			{
				dir.Remove("savegame.save");
			}
		}
	}
	
	public void Quit()
	{
		GetTree().Quit();
	}
}
