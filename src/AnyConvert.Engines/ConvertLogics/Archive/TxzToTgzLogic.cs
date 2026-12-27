using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.XZ → TAR.GZ.</summary>
public sealed class TxzToTgzLogic : ConversionPairLogicBase
{
    public override string From => "txz";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.XZ to TAR.GZ";
}
