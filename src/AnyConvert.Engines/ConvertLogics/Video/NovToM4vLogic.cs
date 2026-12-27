using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → M4V.</summary>
public sealed class NovToM4vLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "m4v";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to M4V";
}
