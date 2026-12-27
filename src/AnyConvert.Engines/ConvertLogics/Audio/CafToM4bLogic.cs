using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for CAF → M4B.</summary>
public sealed class CafToM4bLogic : ConversionPairLogicBase
{
    public override string From => "caf";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "CAF to M4B";
}
