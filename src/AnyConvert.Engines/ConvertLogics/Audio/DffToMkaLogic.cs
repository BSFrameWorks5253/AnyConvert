using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DFF → MKA.</summary>
public sealed class DffToMkaLogic : ConversionPairLogicBase
{
    public override string From => "dff";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DFF to MKA";
}
