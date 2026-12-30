using BaseLib.Abstracts;
using Luke.LukeCode.Extensions;
using Godot;

namespace Luke.LukeCode.Character;

public class LukePotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => Luke.Color;


    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}