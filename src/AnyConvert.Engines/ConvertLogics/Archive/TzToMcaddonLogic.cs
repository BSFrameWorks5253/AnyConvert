using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.Z → Minecraft add-on.</summary>
public sealed class TzToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "tz";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.Z to Minecraft add-on";
}
