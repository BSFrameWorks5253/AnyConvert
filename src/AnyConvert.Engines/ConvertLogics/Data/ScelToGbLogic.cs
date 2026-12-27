using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Sogou dictionary → GenBank.</summary>
public sealed class ScelToGbLogic : ConversionPairLogicBase
{
    public override string From => "scel";
    public override string To => "gb";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Sogou dictionary to GenBank";
}
