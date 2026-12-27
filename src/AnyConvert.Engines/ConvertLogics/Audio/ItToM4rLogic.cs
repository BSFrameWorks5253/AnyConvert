using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for IT (Impulse Tracker module) → M4R.</summary>
public sealed class ItToM4rLogic : ConversionPairLogicBase
{
    public override string From => "it";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "IT (Impulse Tracker module) to M4R";
}
