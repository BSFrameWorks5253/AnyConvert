using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.7Z → TAR.GZ.</summary>
public sealed class Tar7zToTgzLogic : ConversionPairLogicBase
{
    public override string From => "tar7z";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.7Z to TAR.GZ";
}
