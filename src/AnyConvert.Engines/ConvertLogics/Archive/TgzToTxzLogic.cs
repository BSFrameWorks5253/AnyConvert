using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.GZ → TAR.XZ.</summary>
public sealed class TgzToTxzLogic : ConversionPairLogicBase
{
    public override string From => "tgz";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.GZ to TAR.XZ";
}
