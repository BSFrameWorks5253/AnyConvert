using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.XZ → Garry's Mod addon (GMA).</summary>
public sealed class TxzToGmaLogic : ConversionPairLogicBase
{
    public override string From => "txz";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.XZ to Garry's Mod addon (GMA)";
}
