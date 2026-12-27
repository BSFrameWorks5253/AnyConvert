using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft world → XZ.</summary>
public sealed class McworldToXzLogic : ConversionPairLogicBase
{
    public override string From => "mcworld";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft world to XZ";
}
