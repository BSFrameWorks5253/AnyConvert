using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft world → BZ2.</summary>
public sealed class McworldToBz2Logic : ConversionPairLogicBase
{
    public override string From => "mcworld";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft world to BZ2";
}
