using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → 3GP.</summary>
public sealed class UsmToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to 3GP";
}
