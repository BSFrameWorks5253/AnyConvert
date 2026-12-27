using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.Z → GZ.</summary>
public sealed class TzToGzLogic : ConversionPairLogicBase
{
    public override string From => "tz";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.Z to GZ";
}
