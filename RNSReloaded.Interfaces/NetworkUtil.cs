using RNSReloaded.Interfaces.Structs;

namespace RNSReloaded.Interfaces;

public enum TypeToProtobuildType {
    Bool = 65520,
    U8,
    U16,
    U32,
    U64,
    S8,
    S16,
    S32,
    F32,
    F64,
    String
}

public readonly struct NetworkArgs(string name, TypeToProtobuildType type, RValue defaultValue) {
    public string Name { get; } = name;
    public TypeToProtobuildType Type { get; } = type;
    public RValue Default { get; } = defaultValue;
}

public unsafe interface INetworkUtil {
    public delegate void CallbackDelegate(RValue dsmap);

    /// <summary>
    /// Adds a protocol spec to the internal protocol map
    /// </summary>
    /// <param name="protocol">Name of the protocol</param>
    /// <param name="callbackRef">Name of the existing script to call upon recieving this message</param>
    /// <param name="argv">Arguments that will be sent to the callback</param>
    void addProtocolDefinition(string protocol, string callbackRef, params NetworkArgs[] argv);

    /// <summary>
    /// Adds a protocol spec to the internal protocol map
    /// </summary>
    /// <param name="protocol">Name of the protocol</param>
    /// <param name="callbackRef">Function reference of a custom script to call upon recieving this message</param>
    /// <param name="argv">Arguments that will be sent to the callback</param>
    /// <remarks>The function signature should be void function(RValue), where the RValue is a ds_map holding the callback arguments</remarks>
    /// <returns>Delegate that should be stored so that it does not get garbage collected before being called</returns>
    CallbackDelegate addProtocolDefinition(string protocol, CallbackDelegate callbackRef, params NetworkArgs[] argv);

    /// <summary>
    /// Creates a buffer and adds the protocol to it
    /// </summary>
    /// <param name="protocol">Name of the protocol</param>
    /// <param name="argv">Arguments that will be sent to the callback</param>
    /// <returns>Protocol Buffer containing the protocol message</returns>
    RValue? createProtocolBuffer(string protocol, params RValue[] argv);

    /// <summary>
    /// Adds the protocol to an existing protocol buffer
    /// </summary>
    /// <param name="protocol">Name of the protocol</param>
    /// <param name="existingBuffer">Buffer to add protocol to</param>
    /// <param name="argv">Arguments that will be sent to the callback</param>
    void addProtocolToBuffer(string protocol, RValue existingBuffer, params RValue[] argv);

    /// <summary>
    /// Sends the given protocol buffer to client(s)
    /// </summary>
    /// <param name="existingBuffer">Buffer to send</param>
    /// <param name="clientIds">Client ids to send the buffer to, defaults to sending to everyone</param>
    /// <remarks>Deletes the buffer after sending it</remarks>
    void sendProtocolBuffer(RValue existingBuffer, params int[] clientIds);
}
