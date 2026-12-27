using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DFF → M4B.</summary>
public sealed class DffToM4bLogic : ConversionPairLogicBase
{
    public override string From => "dff";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DFF to M4B";
}
