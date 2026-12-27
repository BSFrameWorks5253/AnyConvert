using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.7Z → 7Z.</summary>
public sealed class Tar7zToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "tar7z";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.7Z to 7Z";
}
