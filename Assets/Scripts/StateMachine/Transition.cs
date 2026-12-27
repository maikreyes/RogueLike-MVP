
using System;

namespace Game.Core.States
{
    public class Transition<T> where T : StateMachine<T>
    {
        public Type To { get; }
        public Func<bool> Condition { get; }

        public Transition(Type to, Func<bool> condition)
        {
            To = to;
            Condition = condition;
        }
    }
}