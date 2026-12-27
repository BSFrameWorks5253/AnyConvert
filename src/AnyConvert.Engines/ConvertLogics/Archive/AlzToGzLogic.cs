using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ALZ → GZ.</summary>
public sealed class AlzToGzLogic : ConversionPairLogicBase
{
    public override string From => "alz";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ALZ to GZ";
}
