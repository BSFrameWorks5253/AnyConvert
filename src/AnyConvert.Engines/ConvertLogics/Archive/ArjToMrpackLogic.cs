using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ARJ → Modrinth modpack.</summary>
public sealed class ArjToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "arj";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ARJ to Modrinth modpack";
}
