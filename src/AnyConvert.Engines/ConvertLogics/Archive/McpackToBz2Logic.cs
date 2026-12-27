using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft pack → BZ2.</summary>
public sealed class McpackToBz2Logic : ConversionPairLogicBase
{
    public override string From => "mcpack";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft pack to BZ2";
}
