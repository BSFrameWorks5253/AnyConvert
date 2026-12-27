using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for CAF → WMA.</summary>
public sealed class CafToWmaLogic : ConversionPairLogicBase
{
    public override string From => "caf";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "CAF to WMA";
}
