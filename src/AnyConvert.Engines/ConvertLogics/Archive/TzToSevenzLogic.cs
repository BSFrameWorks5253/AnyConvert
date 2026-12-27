using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.Z → 7Z.</summary>
public sealed class TzToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "tz";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.Z to 7Z";
}
