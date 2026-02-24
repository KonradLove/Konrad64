using OpenTK.Mathematics;

namespace CSProject.shaders
{
    internal class WaterShader : ShaderProgram
    {
        protected UniformMatrix4 transformationU;
        protected UniformMatrix4 projectionU;
        protected UniformMatrix4 viewU;
        protected UniformInteger sizeU;
        protected UniformFloat timeU;
        protected Camera cam;
        public WaterShader(Camera cam) : base("water")
        {
            transformationU = new UniformMatrix4("model", shaderHandle);
            projectionU = new UniformMatrix4("projection", shaderHandle);
            viewU = new UniformMatrix4("view", shaderHandle);
            sizeU = new UniformInteger("size", shaderHandle);
            timeU = new UniformFloat("time", shaderHandle);
            this.cam = cam;
        }
        public Vector3 position;
        public Vector3 scale;
        public Vector3 rotation;
        public override void uploadUniforms()
        {
            transformationU.upload(
                Matrix4.CreateFromQuaternion(Quaternion.FromEulerAngles(rotation)) *
                Matrix4.CreateScale(scale) *
                Matrix4.CreateTranslation(position)
            );
            timeU.upload(Time.time);
            sizeU.upload(64);
            viewU.upload(cam.viewMatrix);
            projectionU.upload(cam.generateProjectionMatrix());
        }
    }
}
