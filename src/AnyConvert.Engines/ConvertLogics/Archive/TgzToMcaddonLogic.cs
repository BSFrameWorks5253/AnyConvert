using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.GZ → Minecraft add-on.</summary>
public sealed class TgzToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "tgz";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.GZ to Minecraft add-on";
}
