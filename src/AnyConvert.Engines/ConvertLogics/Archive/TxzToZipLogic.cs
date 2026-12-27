using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.XZ → ZIP.</summary>
public sealed class TxzToZipLogic : ConversionPairLogicBase
{
    public override string From => "txz";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.XZ to ZIP";
}
