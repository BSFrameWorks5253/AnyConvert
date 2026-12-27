using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for APE → AMR.</summary>
public sealed class ApeToAmrLogic : ConversionPairLogicBase
{
    public override string From => "ape";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "APE to AMR";
}
