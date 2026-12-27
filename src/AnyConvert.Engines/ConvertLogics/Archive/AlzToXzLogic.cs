using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ALZ → XZ.</summary>
public sealed class AlzToXzLogic : ConversionPairLogicBase
{
    public override string From => "alz";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ALZ to XZ";
}
