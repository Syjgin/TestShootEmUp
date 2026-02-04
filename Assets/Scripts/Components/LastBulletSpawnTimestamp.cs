namespace Components
{
    public struct LastBulletSpawnTimestamp
    {
        public float Timestamp { get; private set; }

        public void Set(float timestamp)
        {
            Timestamp = timestamp;
        }
    }
}