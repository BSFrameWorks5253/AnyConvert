using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for BZ2 → Modrinth modpack.</summary>
public sealed class Bz2ToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "bz2";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "BZ2 to Modrinth modpack";
}
