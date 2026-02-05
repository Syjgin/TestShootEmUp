namespace Components
{
    public struct HeroMoney
    {
        public int Value { get; private set; }
        
        public void Init(int value)
        {
            Value = value;
        }

        public void Change(int value)
        {
            Value += value;
        }
    }
}