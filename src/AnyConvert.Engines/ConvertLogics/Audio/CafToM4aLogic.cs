using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for CAF → M4A.</summary>
public sealed class CafToM4aLogic : ConversionPairLogicBase
{
    public override string From => "caf";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "CAF to M4A";
}
