using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → 3GP.</summary>
public sealed class AviToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to 3GP";
}
