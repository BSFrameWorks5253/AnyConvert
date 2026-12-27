using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for GZ → Minecraft world.</summary>
public sealed class GzToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "gz";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "GZ to Minecraft world";
}
