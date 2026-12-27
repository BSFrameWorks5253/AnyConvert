using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.7Z → TAR.</summary>
public sealed class Tar7zToTarLogic : ConversionPairLogicBase
{
    public override string From => "tar7z";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.7Z to TAR";
}
