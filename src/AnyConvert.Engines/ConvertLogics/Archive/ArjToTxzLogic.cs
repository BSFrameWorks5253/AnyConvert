using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ARJ → TAR.XZ.</summary>
public sealed class ArjToTxzLogic : ConversionPairLogicBase
{
    public override string From => "arj";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ARJ to TAR.XZ";
}
