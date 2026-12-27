using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for FBX → OBJ.</summary>
public sealed class FbxToObjLogic : ConversionPairLogicBase
{
    public override string From => "fbx";
    public override string To => "obj";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "FBX to OBJ";
}
