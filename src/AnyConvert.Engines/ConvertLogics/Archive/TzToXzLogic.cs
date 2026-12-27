using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.Z → XZ.</summary>
public sealed class TzToXzLogic : ConversionPairLogicBase
{
    public override string From => "tz";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.Z to XZ";
}
