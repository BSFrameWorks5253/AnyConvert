using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AMR → M4A.</summary>
public sealed class AmrToM4aLogic : ConversionPairLogicBase
{
    public override string From => "amr";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AMR to M4A";
}
