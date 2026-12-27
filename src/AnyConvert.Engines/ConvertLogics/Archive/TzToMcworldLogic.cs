using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.Z → Minecraft world.</summary>
public sealed class TzToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "tz";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.Z to Minecraft world";
}
