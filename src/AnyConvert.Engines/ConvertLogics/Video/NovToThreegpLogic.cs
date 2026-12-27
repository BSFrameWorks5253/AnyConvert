using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → 3GP.</summary>
public sealed class NovToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to 3GP";
}
