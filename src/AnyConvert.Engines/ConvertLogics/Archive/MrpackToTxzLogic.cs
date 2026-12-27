using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Modrinth modpack → TAR.XZ.</summary>
public sealed class MrpackToTxzLogic : ConversionPairLogicBase
{
    public override string From => "mrpack";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Modrinth modpack to TAR.XZ";
}
