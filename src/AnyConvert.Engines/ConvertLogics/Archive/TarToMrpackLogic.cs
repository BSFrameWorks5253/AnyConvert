using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR → Modrinth modpack.</summary>
public sealed class TarToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "tar";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR to Modrinth modpack";
}
