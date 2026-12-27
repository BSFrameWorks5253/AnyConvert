using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → AVI.</summary>
public sealed class ThreegpToAviLogic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "avi";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to AVI";
}
