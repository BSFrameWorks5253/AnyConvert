using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LHA → TAR.XZ.</summary>
public sealed class LhaToTxzLogic : ConversionPairLogicBase
{
    public override string From => "lha";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LHA to TAR.XZ";
}
