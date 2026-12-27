using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZIP → TAR.XZ.</summary>
public sealed class ZipToTxzLogic : ConversionPairLogicBase
{
    public override string From => "zip";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZIP to TAR.XZ";
}
