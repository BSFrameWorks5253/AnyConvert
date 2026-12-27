using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ARJ → TAR.</summary>
public sealed class ArjToTarLogic : ConversionPairLogicBase
{
    public override string From => "arj";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ARJ to TAR";
}
