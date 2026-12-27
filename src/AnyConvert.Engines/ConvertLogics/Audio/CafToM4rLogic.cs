using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for CAF → M4R.</summary>
public sealed class CafToM4rLogic : ConversionPairLogicBase
{
    public override string From => "caf";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "CAF to M4R";
}
