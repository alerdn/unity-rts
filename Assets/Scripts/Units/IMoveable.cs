using UnityEngine;

namespace DynamicSquad.RTS.Units
{
    public interface IMoveable
    {
        void MoveTo(Vector3 destination);
    }
}