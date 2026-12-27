using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DFF → M4R.</summary>
public sealed class DffToM4rLogic : ConversionPairLogicBase
{
    public override string From => "dff";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DFF to M4R";
}
