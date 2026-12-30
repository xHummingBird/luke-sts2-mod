using BaseLib.Abstracts;
using BaseLib.Utils;
using Luke.LukeCode.Character;

namespace Luke.LukeCode.Potions;

[Pool(typeof(LukePotionPool))]
public abstract class LukePotion : CustomPotionModel;