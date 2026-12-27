using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Z → TAR.XZ.</summary>
public sealed class ZToTxzLogic : ConversionPairLogicBase
{
    public override string From => "z";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Z to TAR.XZ";
}
