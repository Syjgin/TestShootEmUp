namespace Components
{
    public struct HpChanged
    {
        public int Amount {get; private set;}

        public void Init(int amount)
        {
            Amount = amount;
        }
    }
}