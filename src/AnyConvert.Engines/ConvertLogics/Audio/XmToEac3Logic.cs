using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for XM (FastTracker 2 module) → E-AC3.</summary>
public sealed class XmToEac3Logic : ConversionPairLogicBase
{
    public override string From => "xm";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "XM (FastTracker 2 module) to E-AC3";
}
