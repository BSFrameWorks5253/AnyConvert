using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → 3GP.</summary>
public sealed class OgvToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to 3GP";
}
