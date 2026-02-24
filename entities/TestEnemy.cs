using CSProject.particles;
using OpenTK.Mathematics;

namespace CSProject.entities
{
    internal class TestEnemy : Entity
    {
        private Player player;
        private Map map;
        public TestEnemy(Vector3 position, IRenderable model, Player player, Map map) : base(position, model)
        {
            this.player = player;
            this.map = map;
        }
        float speed = 5f;
        bool dead = false;
        float dieTime = 0f;
        float velY = 0f;
        public override void Tick()
        {
            if (dead)
            {
                opacity = 2f - (Time.time - dieTime);
                if (Time.time - dieTime > 2f)
                {
                    Destroy();
                }
            }
            float dist = Vector3.Distance(player.position, position);
            bool moving = dist < 20f && !dead;
            Vector3 moveVec = new Vector3();
            moveVec.Y = -0.1f;
            if (moving)
            {
                Vector3 dir = (player.position - position).Normalized();
                moveVec = dir * Time.deltaTime * speed;
                moveVec.Y = 0f;

                rotation.Y = -MathF.Atan2(position.Z-player.position.Z, position.X-player.position.X)-MathF.PI/2f;
                //rotation.Y = MathF.Acos(dir.X)+MathF.PI/2f;
            }
            if (map.sphereHitsMap(position, 1.1f, true).hit)
            {
                velY = moving ? 0.2f : 0f;
            }
            else
            {
                velY -= 2f * Time.deltaTime;
            }
            moveVec.Y = velY;
            MoveResult result = map.tryMove(position, moveVec, 1f);
            position = result.pos;
            
            if(dist < 4f && !dead)
            {
                if(player.velY < 0)
                {
                    scale.Y = 0.2f;
                    dead = true;
                    dieTime = Time.time;
                    player.velY = 0.5f;
                    entities.addEntity(new Coin(position, player, 5f, map));
                    entities.addEntity(new ParticleSystem(position, Toolbox.particleTemplates["kill"]));
                }
                else
                {
                    player.Damage(1);
                }
            }
        }
    }
}
