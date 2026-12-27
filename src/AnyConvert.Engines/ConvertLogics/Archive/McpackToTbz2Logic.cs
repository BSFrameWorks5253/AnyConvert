using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft pack → TAR.BZ2.</summary>
public sealed class McpackToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "mcpack";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft pack to TAR.BZ2";
}
