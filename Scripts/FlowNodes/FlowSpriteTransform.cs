using Godot;
using System;

public partial class FlowSpriteTransform : FlowNode
{
	[Export]
	public Sprite2D targetSprite;
	
	[Export]
	public bool changeSize;
	[Export]
	public Vector2 goalSize;
	protected Vector2 startDimensions;
	
	[Export]
	public bool changeAlpha;
	[Export]
	public float goalAlpha;
	protected float startAlpha;
	
	[Export]
	public double timeToGoal;
	protected double timeCount;
	
	public override void Play()
	{
		if (changeSize)
		{
			startDimensions = targetSprite.Scale;
		}
		if (changeAlpha)
		{
			startAlpha = targetSprite.SelfModulate.A;
		}
		if (!targetSprite.IsVisible())
		{
			targetSprite.SetVisible(true);
		}
		timeCount = timeToGoal;
		base.Play();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (isFlowing)
		{
			timeCount -= delta;
			
			if (changeSize)
			{
				float newX = (float)Mathf.Lerp(startDimensions.X, goalSize.X, (timeToGoal - timeCount) / timeToGoal);
				float newY = (float)Mathf.Lerp(startDimensions.Y, goalSize.Y, (timeToGoal - timeCount) / timeToGoal);
				targetSprite.Scale = new Vector2(newX, newY);
			}
			if (changeAlpha)
			{
				float newAlpha = (float)Mathf.Lerp(startAlpha, goalAlpha, (timeToGoal - timeCount) / timeToGoal);
				targetSprite.SelfModulate = new Color(targetSprite.SelfModulate, newAlpha);
			}
			
			if (timeCount <= 0)
			{
				End();
			}
		}
	}
}
