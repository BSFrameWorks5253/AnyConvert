using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for AAB (Android App Bundle) → Modrinth modpack.</summary>
public sealed class AabToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "aab";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "AAB (Android App Bundle) to Modrinth modpack";
}
