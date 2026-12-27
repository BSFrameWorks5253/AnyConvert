using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.7Z → Modrinth modpack.</summary>
public sealed class Tar7zToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "tar7z";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.7Z to Modrinth modpack";
}
