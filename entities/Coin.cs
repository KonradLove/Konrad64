using CSProject.particles;
using OpenTK.Mathematics;

namespace CSProject.entities
{
    internal class Coin : Entity
    {
        private Player player;
        private bool hasGravity = false;
        private float velY;
        private Map map;
        private float spawnTime = 0f;
        public Coin(Vector3 position, Player player) : base(position, Toolbox.models["coin"])
        {
            this.player = player;
        }
        public Coin(Vector3 position, Player player, float velY, Map map) : base(position, Toolbox.models["coin"])
        {
            this.player = player;
            this.velY = velY;
            hasGravity = true;
            this.map = map;
            spawnTime = Time.time;
        }

        public override void Tick()
        {
            rotation.Y += Time.deltaTime * 3f;
            if(Time.time-spawnTime>0.5f && Vector3.Distance(player.position, position) < 2f)
            {
                Destroy();
                PlayerData.COINS++;
                entities.addEntity(new ParticleSystem(position, Toolbox.particleTemplates["coin"]));
            }
            if (hasGravity)
            {
                Vector3 moveDelta = Vector3.UnitY * velY * Time.deltaTime;
                MoveResult result = map.tryMove(position, moveDelta, 1f);
                position.Y = result.pos.Y;
                velY -= Time.deltaTime * 12f;
                if(map.sphereHitsMap(position, 1.2f, true).hit)
                {
                    if(MathF.Abs(velY) < 0.05f)
                    {
                        hasGravity = false;
                    }
                    else
                    {

                        velY = -velY*0.6f;
                    }
                }
            }
        }
    }
}
