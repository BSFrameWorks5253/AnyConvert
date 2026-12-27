using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.Z → TAR.</summary>
public sealed class TzToTarLogic : ConversionPairLogicBase
{
    public override string From => "tz";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.Z to TAR";
}
