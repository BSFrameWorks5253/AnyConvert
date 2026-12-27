using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Sogou dictionary → GPL (GIMP palette).</summary>
public sealed class ScelToGplLogic : ConversionPairLogicBase
{
    public override string From => "scel";
    public override string To => "gpl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Sogou dictionary to GPL (GIMP palette)";
}
