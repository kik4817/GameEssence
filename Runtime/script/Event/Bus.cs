using UnityEngine;

namespace Essence
{
    public class Bus<T> where T : IEvent
    {
        public delegate void Event(T evt);
        public static event Event Onevent;
        public static void Raise(T evt) => Onevent?.Invoke(evt);
    }
    
    public interface IEvent
    {

    }
}
