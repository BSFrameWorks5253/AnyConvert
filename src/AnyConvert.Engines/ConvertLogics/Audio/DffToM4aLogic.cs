using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DFF → M4A.</summary>
public sealed class DffToM4aLogic : ConversionPairLogicBase
{
    public override string From => "dff";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DFF to M4A";
}
