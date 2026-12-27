using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR → TAR.XZ.</summary>
public sealed class TarToTxzLogic : ConversionPairLogicBase
{
    public override string From => "tar";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR to TAR.XZ";
}
