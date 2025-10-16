using Godot;
using System;

public partial class FlowSkillUnlock : FlowNode
{
	[Export]
	GameManager.SkillsEnum unlockSkill;
	
	public override void Play()
	{
		string skillFlag = "";
		
		switch (unlockSkill)
		{
			case GameManager.SkillsEnum.SPELL_1:
				skillFlag = "FIRST_SPELL_UNLOCKED";
				break;
			case GameManager.SkillsEnum.SPELL_2:
				skillFlag = "SECOND_SPELL_UNLOCKED";
				break;
			case GameManager.SkillsEnum.SPELL_3:
				skillFlag = "THIRD_SPELL_UNLOCKED";
				break;
			case GameManager.SkillsEnum.SPELL_4:
				skillFlag = "FOURTH_SPELL_UNLOCKED";
				break;
		}
		
		FlagManager.instance.SetFlag(skillFlag, true);
		UIManager.instance.UnlockSkill(unlockSkill);
		
		base.Play();
		End();
	}
}
