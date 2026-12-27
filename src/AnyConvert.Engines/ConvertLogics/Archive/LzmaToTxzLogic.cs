using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LZMA → TAR.XZ.</summary>
public sealed class LzmaToTxzLogic : ConversionPairLogicBase
{
    public override string From => "lzma";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LZMA to TAR.XZ";
}
