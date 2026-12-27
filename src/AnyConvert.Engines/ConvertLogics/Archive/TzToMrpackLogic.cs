using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.Z → Modrinth modpack.</summary>
public sealed class TzToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "tz";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.Z to Modrinth modpack";
}
