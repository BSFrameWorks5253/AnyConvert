using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → IVF.</summary>
public sealed class MovToIvfLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "ivf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to IVF";
}
