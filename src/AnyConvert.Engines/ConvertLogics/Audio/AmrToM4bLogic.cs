using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AMR → M4B.</summary>
public sealed class AmrToM4bLogic : ConversionPairLogicBase
{
    public override string From => "amr";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AMR to M4B";
}
