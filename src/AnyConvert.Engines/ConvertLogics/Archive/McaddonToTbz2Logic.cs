using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft add-on → TAR.BZ2.</summary>
public sealed class McaddonToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "mcaddon";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft add-on to TAR.BZ2";
}
