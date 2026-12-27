using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for CAF → WEBA.</summary>
public sealed class CafToWebaLogic : ConversionPairLogicBase
{
    public override string From => "caf";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "CAF to WEBA";
}
