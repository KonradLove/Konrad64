using CSProject.entities;
using OpenTK.Mathematics;

namespace CSProject.shaders
{
    internal class ComplexEntityShader : EntityShader
    {
        protected UniformFloat blendU;
        public ComplexEntityShader(Camera cam) : base(cam,"default")
        {
            blendU = new UniformFloat("blend", shaderHandle);
        }
        public SubEntity? currentSubEntity;
        public override void uploadUniforms()
        {
            if (currentSubEntity == null || currentEntity==null) return;
            blendU.upload(1f);
            transformationU.upload(
                Matrix4.CreateFromQuaternion(Quaternion.FromEulerAngles(currentSubEntity.rotation + currentEntity.rotation)) *
                Matrix4.CreateScale(currentSubEntity.scale * currentEntity.scale) *
                Matrix4.CreateTranslation(currentSubEntity.position+currentEntity.position)
            );
            viewU.upload(cam.viewMatrix);
            projectionU.upload(cam.generateProjectionMatrix());
        }
    }
}
