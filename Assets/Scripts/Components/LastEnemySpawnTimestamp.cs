namespace Components
{
    public struct LastEnemySpawnTimestamp
    {
        public float Timestamp { get; private set; }

        public void Set(float timestamp)
        {
            Timestamp = timestamp;
        }
    }
}