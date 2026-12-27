using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR → GZ.</summary>
public sealed class TarToGzLogic : ConversionPairLogicBase
{
    public override string From => "tar";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR to GZ";
}
