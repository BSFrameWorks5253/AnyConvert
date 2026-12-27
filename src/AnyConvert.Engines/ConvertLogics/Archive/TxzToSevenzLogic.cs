using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.XZ → 7Z.</summary>
public sealed class TxzToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "txz";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.XZ to 7Z";
}
