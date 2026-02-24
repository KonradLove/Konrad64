using OpenTK.Mathematics;

namespace CSProject.entities
{
    internal class SubEntity
    {
        public IRenderable model;
        public Vector3 position;
        public Vector3 scale;
        public Vector3 rotation;

        public SubEntity(IRenderable model, Vector3 position, Vector3 scale)
        {
            this.model = model;
            this.position = position;
            this.scale = scale;
            this.rotation = Vector3.Zero;
        }
        public SubEntity(IRenderable model)
        {
            this.model = model;
            this.position = Vector3.Zero;
            this.scale = Vector3.One;
            this.rotation = Vector3.Zero;
        }
    }
}
