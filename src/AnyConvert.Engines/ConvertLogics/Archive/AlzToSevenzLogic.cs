using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ALZ → 7Z.</summary>
public sealed class AlzToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "alz";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ALZ to 7Z";
}
