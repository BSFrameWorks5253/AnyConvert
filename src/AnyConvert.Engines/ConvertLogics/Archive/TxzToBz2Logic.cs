using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.XZ → BZ2.</summary>
public sealed class TxzToBz2Logic : ConversionPairLogicBase
{
    public override string From => "txz";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.XZ to BZ2";
}
