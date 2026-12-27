using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → 3GP.</summary>
public sealed class FlcToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to 3GP";
}
