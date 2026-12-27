using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.XZ → TAR.</summary>
public sealed class TxzToTarLogic : ConversionPairLogicBase
{
    public override string From => "txz";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.XZ to TAR";
}
