using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LHA → Modrinth modpack.</summary>
public sealed class LhaToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "lha";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LHA to Modrinth modpack";
}
