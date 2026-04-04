using UnityEngine;
using UnityEngine.AI;

namespace DynamicSquad.RTS.Units
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class Worker : MonoBehaviour, ISelectable, IMoveable
    {
        [SerializeField] private GameObject _decalProjector;

        private NavMeshAgent _agent;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
        }

        private void Start()
        {
            Deselect();
        }

        public void Select()
        {
            if (_decalProjector != null)
            {
                _decalProjector.SetActive(true);
            }
        }

        public void Deselect()
        {
            if (_decalProjector != null)
            {
                _decalProjector.SetActive(false);
            }
        }

        public void MoveTo(Vector3 destination)
        {
            _agent.SetDestination(destination);
        }
    }
}