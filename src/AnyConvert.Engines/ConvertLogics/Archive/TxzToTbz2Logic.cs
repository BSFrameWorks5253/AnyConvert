using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.XZ → TAR.BZ2.</summary>
public sealed class TxzToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "txz";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.XZ to TAR.BZ2";
}
