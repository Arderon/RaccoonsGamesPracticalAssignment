namespace Game2048.Events
{
    /// <summary>
    /// Immutable value object carrying cube state information for events.
    /// Avoids passing MonoBehaviour references through the event bus.
    /// </summary>
    public readonly struct CubeData
    {
        public readonly int Value;
        public readonly int InstanceId;

        public CubeData(int value, int instanceId)
        {
            Value = value;
            InstanceId = instanceId;
        }

        public override string ToString() => $"Cube[id={InstanceId}, value={Value}]";
    }
}
