using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AMR → M4R.</summary>
public sealed class AmrToM4rLogic : ConversionPairLogicBase
{
    public override string From => "amr";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AMR to M4R";
}
