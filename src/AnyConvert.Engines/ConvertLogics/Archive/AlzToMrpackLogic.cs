using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ALZ → Modrinth modpack.</summary>
public sealed class AlzToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "alz";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ALZ to Modrinth modpack";
}
