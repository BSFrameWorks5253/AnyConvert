using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for XZ → BZ2.</summary>
public sealed class XzToBz2Logic : ConversionPairLogicBase
{
    public override string From => "xz";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "XZ to BZ2";
}
