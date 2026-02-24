using CSProject.shaders;
using OpenTK.Mathematics;

namespace CSProject.entities
{
    internal class ComplexEntity : Entity
    {
        protected SubEntity[] subEntities;
        public ComplexEntity(SubEntity[] subEntities, Vector3 position) : base(position, (EntityShader)Toolbox.shaders["complex"])
        {
            this.subEntities = subEntities;
        }
        public override void Render()
        {
            ComplexEntityShader shader = (ComplexEntityShader)shaderProgram;

            shader.bind();
            shader.currentEntity = this;
            foreach (SubEntity entity in subEntities)
            {
                shader.currentSubEntity = entity;
                shader.uploadUniforms();
                entity.model.Bind();
                entity.model.Render();
                entity.model.Unbind();
            }
            shader.unbind();
        }
    }
}
