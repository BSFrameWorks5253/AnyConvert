using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for FBX → GLB.</summary>
public sealed class FbxToGlbLogic : ConversionPairLogicBase
{
    public override string From => "fbx";
    public override string To => "glb";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "FBX to GLB";
}
