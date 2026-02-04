namespace Components
{
    public struct GameState
    {
        public bool IsRunning  { get; private set; }
        
        public void SetRunning(bool isRunning)
        {
            IsRunning = isRunning;
        }
    }
}