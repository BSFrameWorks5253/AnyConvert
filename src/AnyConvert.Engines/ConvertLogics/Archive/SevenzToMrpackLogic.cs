using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for 7Z → Modrinth modpack.</summary>
public sealed class SevenzToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "7z";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "7Z to Modrinth modpack";
}
