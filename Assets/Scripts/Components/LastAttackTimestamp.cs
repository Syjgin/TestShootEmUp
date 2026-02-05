namespace Components
{
    public struct LastAttackTimestamp
    {
        public float Timestamp { get; private set; }

        public void Set(float timestamp)
        {
            Timestamp = timestamp;
        }
    }
}