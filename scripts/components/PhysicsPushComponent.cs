using Godot;


[GlobalClass]
public partial class PhysicsPushComponent : Node
{
    [Export] public float PushForce = 20.0f;
    [Export] public CharacterBody2D Body;

    public override void _PhysicsProcess(double delta)
    {
        for (int i = 0; i < Body.GetSlideCollisionCount(); i++)
        {
            var c = Body.GetSlideCollision(i);
            if (c.GetCollider() is RigidBody2D coll)
            {
                coll.ApplyCentralImpulse(-c.GetNormal() * PushForce);
            }
        }
    }
}
