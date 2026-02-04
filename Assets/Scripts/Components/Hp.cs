using UnityEngine;

namespace Components
{
    public struct Hp
    {
        public int Value { get; private set; }

        public void Init(int value)
        {
            Value = value;
        }
        
        public void Change(int amount)
        {
            var temp = Value + amount;
            Value = Mathf.Max(0, temp);
        }
        
        public bool IsDead => Value == 0;
    }
}