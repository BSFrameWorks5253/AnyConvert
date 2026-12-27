using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LZ → TAR.XZ.</summary>
public sealed class LzToTxzLogic : ConversionPairLogicBase
{
    public override string From => "lz";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LZ to TAR.XZ";
}
