using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → 3GP.</summary>
public sealed class NutToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to 3GP";
}
