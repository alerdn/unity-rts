using System;
using UnityEngine;

namespace DynamicSquad.RTS.Player
{
    [Serializable]
    public class CameraConfig
    {
        [field: SerializeField] public bool EnableEdgePanning { get; private set; } = true;
        [field: SerializeField] public float MousePanSpeed { get; private set; } = 5;
        [field: SerializeField] public float EdgePanSize { get; private set; } = 50;

        [field: SerializeField] public float KeyboardPanSpeed { get; private set; } = 15;

        [field: SerializeField] public float ZoomSpeed { get; private set; } = 5;
        [field: SerializeField] public float MinZoomDistance { get; private set; } = 7.5f;

        [field: SerializeField] public float RotationSpeed { get; private set; } = 5;
        [field: SerializeField]
        public Vector2[] RotationValues { get; private set; } = new Vector2[]
        {
            new(0, -8),
            new(-8, 0),
            new(0, 8),
            new(8, 0),
        };
    }
}