using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ALZ → TAR.XZ.</summary>
public sealed class AlzToTxzLogic : ConversionPairLogicBase
{
    public override string From => "alz";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ALZ to TAR.XZ";
}
