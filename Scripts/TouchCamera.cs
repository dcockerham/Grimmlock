using Godot;
using System;

public partial class TouchCamera : Camera2D
{
	float minZoom = 0.75f;
	float maxZoom = 2f;
	float zoomSensitivity = 10f;
	float zoomSpeed = 0.03f;
	Godot.Collections.Dictionary events = new Godot.Collections.Dictionary();
	float lastDragDistance = 0f;
	
	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventScreenTouch eventTouch)
		{
			if (eventTouch.Pressed)
			{
				events[eventTouch.Index] = eventTouch.Position;
			}
			else
			{
				events.Remove(eventTouch.Index);
			}
		}
		
		if (@event is InputEventScreenDrag eventDrag)
		{
			events[eventDrag.Index] = eventDrag.Position;
			//if (events.Count == 1)
			//{
				//Position += eventDrag.Relative.Rotated(Rotation) * Zoom.X;
			//}
			//else 
			if (events.Count == 2)
			{
				var dragDistance = ((Vector2)events[0]).DistanceTo((Vector2)events[1]);
				if (Mathf.Abs(dragDistance - lastDragDistance) > zoomSensitivity)
				{
					var newZoom = (dragDistance < lastDragDistance) ? (1 - zoomSpeed) : (1 + zoomSpeed);
					newZoom = Mathf.Clamp(Zoom.X * newZoom, minZoom, maxZoom);
					Zoom = Vector2.One * newZoom;
					lastDragDistance = dragDistance;
				}
			}
		}
	}
}
