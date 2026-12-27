using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZXP (Adobe extension) → Modrinth modpack.</summary>
public sealed class ZxpToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "zxp";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZXP (Adobe extension) to Modrinth modpack";
}
