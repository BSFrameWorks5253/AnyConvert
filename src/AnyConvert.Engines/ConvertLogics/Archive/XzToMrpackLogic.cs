using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for XZ → Modrinth modpack.</summary>
public sealed class XzToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "xz";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "XZ to Modrinth modpack";
}
