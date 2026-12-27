using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.XZ → XZ.</summary>
public sealed class TxzToXzLogic : ConversionPairLogicBase
{
    public override string From => "txz";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.XZ to XZ";
}
