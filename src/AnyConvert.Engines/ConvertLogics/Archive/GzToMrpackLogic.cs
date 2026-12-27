using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for GZ → Modrinth modpack.</summary>
public sealed class GzToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "gz";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "GZ to Modrinth modpack";
}
