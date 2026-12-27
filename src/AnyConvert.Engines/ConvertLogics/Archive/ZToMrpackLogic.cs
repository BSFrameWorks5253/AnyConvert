using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Z → Modrinth modpack.</summary>
public sealed class ZToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "z";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Z to Modrinth modpack";
}
