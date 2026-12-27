using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Z → TAR.</summary>
public sealed class ZToTarLogic : ConversionPairLogicBase
{
    public override string From => "z";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Z to TAR";
}
