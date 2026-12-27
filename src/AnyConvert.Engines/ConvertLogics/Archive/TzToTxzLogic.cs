using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.Z → TAR.XZ.</summary>
public sealed class TzToTxzLogic : ConversionPairLogicBase
{
    public override string From => "tz";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.Z to TAR.XZ";
}
