using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for RPM → Modrinth modpack.</summary>
public sealed class RpmToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "rpm";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "RPM to Modrinth modpack";
}
