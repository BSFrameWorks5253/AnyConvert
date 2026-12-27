using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for GZ → 7Z.</summary>
public sealed class GzToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "gz";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "GZ to 7Z";
}
