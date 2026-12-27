using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for RAR → BZ2.</summary>
public sealed class RarToBz2Logic : ConversionPairLogicBase
{
    public override string From => "rar";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "RAR to BZ2";
}
