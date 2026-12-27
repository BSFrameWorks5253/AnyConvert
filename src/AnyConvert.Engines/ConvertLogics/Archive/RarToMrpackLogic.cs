using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for RAR → Modrinth modpack.</summary>
public sealed class RarToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "rar";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "RAR to Modrinth modpack";
}
