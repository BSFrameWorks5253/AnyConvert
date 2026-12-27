using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for CAF → MKA.</summary>
public sealed class CafToMkaLogic : ConversionPairLogicBase
{
    public override string From => "caf";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "CAF to MKA";
}
