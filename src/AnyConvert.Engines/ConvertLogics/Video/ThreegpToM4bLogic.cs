using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → M4B.</summary>
public sealed class ThreegpToM4bLogic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to M4B";
}
