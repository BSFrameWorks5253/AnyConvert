using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → WEBA.</summary>
public sealed class ThreegpToWebaLogic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to WEBA";
}
