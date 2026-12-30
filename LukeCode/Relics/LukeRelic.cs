using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Luke.LukeCode.Character;
using Luke.LukeCode.Extensions;
using Godot;

namespace Luke.LukeCode.Relics;

[Pool(typeof(LukeRelicPool))]
public abstract class LukeRelic : CustomRelicModel
{
    public override string PackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".RelicImagePath();

    protected override string PackedIconOutlinePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_outline.png".RelicImagePath();

    protected override string BigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigRelicImagePath();
}