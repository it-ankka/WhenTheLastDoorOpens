using Godot;
using Godot.Collections;

[GlobalClass]
public partial class DetectionComponent : Node2D
{
    [Export] public RayCast2D SightRay { get; private set; }
    [Export] public Area2D HearingArea { get; private set; }
    [Export] public Area2D VisionArea { get; private set; }

    public Array<Area2D> GetDetected()
    {
        var detected = HearingArea.GetOverlappingAreas();
        var areas = VisionArea.GetOverlappingAreas();
        foreach (var area in areas)
        {
            if (!detected.Contains(area) && !VisionBlocked(area.GlobalPosition))
                detected.Add(area);
        }
        return detected;
    }

    private bool VisionBlocked(Vector2 position)
    {
        SightRay.TargetPosition = SightRay.ToLocal(position);
        return SightRay.IsColliding();
    }
}
