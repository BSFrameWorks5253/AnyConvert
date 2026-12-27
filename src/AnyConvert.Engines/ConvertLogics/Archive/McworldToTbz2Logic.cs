using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft world → TAR.BZ2.</summary>
public sealed class McworldToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "mcworld";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft world to TAR.BZ2";
}
