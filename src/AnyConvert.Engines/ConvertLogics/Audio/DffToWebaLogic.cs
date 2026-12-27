using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DFF → WEBA.</summary>
public sealed class DffToWebaLogic : ConversionPairLogicBase
{
    public override string From => "dff";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DFF to WEBA";
}
