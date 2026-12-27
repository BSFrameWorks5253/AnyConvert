using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR → XZ.</summary>
public sealed class TarToXzLogic : ConversionPairLogicBase
{
    public override string From => "tar";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR to XZ";
}
