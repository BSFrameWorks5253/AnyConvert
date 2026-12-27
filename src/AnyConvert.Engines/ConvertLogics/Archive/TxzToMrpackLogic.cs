using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.XZ → Modrinth modpack.</summary>
public sealed class TxzToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "txz";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.XZ to Modrinth modpack";
}
