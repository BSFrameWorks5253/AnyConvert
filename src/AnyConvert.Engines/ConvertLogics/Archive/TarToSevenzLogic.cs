using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR → 7Z.</summary>
public sealed class TarToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "tar";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR to 7Z";
}
