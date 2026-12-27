using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for APE → M4R.</summary>
public sealed class ApeToM4rLogic : ConversionPairLogicBase
{
    public override string From => "ape";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "APE to M4R";
}
