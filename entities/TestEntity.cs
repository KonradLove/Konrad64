using OpenTK.Mathematics;

namespace CSProject.entities
{
    internal class TestEntity : Entity
    {
        float yPos = 0;
        float t = 0;
        public TestEntity(Vector3 position, IRenderable model) : base(position, model)
        {
            yPos = position.Y;
            t = position.X * position.Y * position.Z;
        }

        public override void Tick()
        {
            position.Y = yPos + MathF.Sin(t)*1.5f;
            rotation.X += (float)Time.deltaTime;
            rotation.Y += (float)Time.deltaTime;
            rotation.Z += (float)Time.deltaTime;
            t += (float)Time.deltaTime;

        }
    }
}
