using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.LZ → Minecraft add-on.</summary>
public sealed class TlzToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "tlz";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.LZ to Minecraft add-on";
}
