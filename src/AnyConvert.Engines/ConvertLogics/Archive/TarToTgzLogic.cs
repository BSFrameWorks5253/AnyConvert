using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR → TAR.GZ.</summary>
public sealed class TarToTgzLogic : ConversionPairLogicBase
{
    public override string From => "tar";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR to TAR.GZ";
}
