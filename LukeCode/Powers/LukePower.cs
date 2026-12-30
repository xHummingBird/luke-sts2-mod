using BaseLib.Abstracts;
using BaseLib.Extensions;
using Luke.LukeCode.Extensions;
using Godot;

namespace Luke.LukeCode.Powers;

public abstract class LukePower : CustomPowerModel
{
    //Loads from Luke/images/powers/your_power.png
    public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
    public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();
}