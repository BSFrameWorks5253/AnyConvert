using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AMR → MKA.</summary>
public sealed class AmrToMkaLogic : ConversionPairLogicBase
{
    public override string From => "amr";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AMR to MKA";
}
