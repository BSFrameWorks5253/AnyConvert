using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.XZ → GZ.</summary>
public sealed class TxzToGzLogic : ConversionPairLogicBase
{
    public override string From => "txz";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.XZ to GZ";
}
