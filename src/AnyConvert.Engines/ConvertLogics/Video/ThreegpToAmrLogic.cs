using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → AMR.</summary>
public sealed class ThreegpToAmrLogic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to AMR";
}
