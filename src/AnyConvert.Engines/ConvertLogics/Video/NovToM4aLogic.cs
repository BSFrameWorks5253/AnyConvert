using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → M4A.</summary>
public sealed class NovToM4aLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to M4A";
}
