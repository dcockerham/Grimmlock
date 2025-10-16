using Godot;
using System;
using Godot.Collections;

public partial class FlagManager : Node
{
	public static FlagManager instance;
	
	private Godot.Collections.Array<string> flagNames = 
	[
		"FIRST_SPELL_UNLOCKED",
		"SECOND_SPELL_UNLOCKED",
		"THIRD_SPELL_UNLOCKED",
		"FOURTH_SPELL_UNLOCKED",
		
		"SM_CRYSTAL_CURSE_FOUND",
		"SM_FOREST_ENTERED",
		"SM_FOREST_CURSE_RELEASED",
		"SM_CURSED_VILLAGER_CURED",
		"SM_SWORD_FAILED",
		"SM_SWORD_TAKEN",
		"SM_MONSTER_TRACKED",
		"SM_MONSTER_DEFEATED"
	];
	
	private Dictionary FlagValues = new Dictionary();
	
	public override void _Ready()
	{
		instance = this;
		foreach (string flagName in flagNames)
		{
			FlagValues[flagName] = false;
		}
	}
	
	public bool GetFlag(string flagName)
	{
		return (bool)FlagValues[flagName];
	}
	
	public void SetFlag(string flagName, bool setValue)
	{
		FlagValues[flagName] = setValue;
		
		// auto-save game when flags are updated
		GameManager.instance.SaveGame();
	}
	
	public Godot.Collections.Dictionary Save()
	{
		return FlagValues;
	}
	
	public void Load(Godot.Collections.Dictionary loadData)
	{
		foreach (var (key, value) in loadData)
		{
			FlagValues[key] = value;
		}
	}
}
