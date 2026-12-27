using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.7Z → TAR.XZ.</summary>
public sealed class Tar7zToTxzLogic : ConversionPairLogicBase
{
    public override string From => "tar7z";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.7Z to TAR.XZ";
}
