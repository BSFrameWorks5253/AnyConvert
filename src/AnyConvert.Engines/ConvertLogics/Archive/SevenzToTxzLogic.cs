using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for 7Z → TAR.XZ.</summary>
public sealed class SevenzToTxzLogic : ConversionPairLogicBase
{
    public override string From => "7z";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "7Z to TAR.XZ";
}
