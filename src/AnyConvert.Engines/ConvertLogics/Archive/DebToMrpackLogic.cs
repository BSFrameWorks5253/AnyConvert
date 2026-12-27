using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DEB → Modrinth modpack.</summary>
public sealed class DebToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "deb";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DEB to Modrinth modpack";
}
