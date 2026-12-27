using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → 3GP.</summary>
public sealed class DvToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to 3GP";
}
