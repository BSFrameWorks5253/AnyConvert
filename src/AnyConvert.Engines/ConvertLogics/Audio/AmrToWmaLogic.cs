using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AMR → WMA.</summary>
public sealed class AmrToWmaLogic : ConversionPairLogicBase
{
    public override string From => "amr";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AMR to WMA";
}
