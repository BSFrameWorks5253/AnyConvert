using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.LZ → BZ2.</summary>
public sealed class TlzToBz2Logic : ConversionPairLogicBase
{
    public override string From => "tlz";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.LZ to BZ2";
}
