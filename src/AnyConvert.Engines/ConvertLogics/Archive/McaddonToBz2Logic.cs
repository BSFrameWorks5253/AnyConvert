using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft add-on → BZ2.</summary>
public sealed class McaddonToBz2Logic : ConversionPairLogicBase
{
    public override string From => "mcaddon";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft add-on to BZ2";
}
