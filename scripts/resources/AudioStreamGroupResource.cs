using Godot;
using Godot.Collections;

[GlobalClass]
public partial class AudioStreamGroupResource : Resource
{
  [Export] public StringName GroupName;
  [Export] public Array<AudioStream> Streams;
}
