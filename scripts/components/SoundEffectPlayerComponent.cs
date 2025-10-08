using Godot;
using Godot.Collections;

[GlobalClass]
public partial class SoundEffectPlayerComponent : AudioStreamPlayer2D
{
  AudioStreamGroupResource SoundEffect;
  [Export] Array<AudioStreamGroupResource> SoundEffects = new Array<AudioStreamGroupResource>();

  public void PlaySoundEffect(StringName SoundEffectName)
  {
    foreach (var group in SoundEffects)
    {
      if (group.GroupName == SoundEffectName)
      {
        SoundEffect = group;
        Stream = SoundEffect.Streams.PickRandom();
        Play(0);
        return;
      }
    }
    GD.PrintErr("No audiostream found with name:", SoundEffectName);
  }
}
