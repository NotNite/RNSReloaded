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
    /// Creates and adds a protocol spec to the internal protocol map
    /// </summary>
    /// <param name="protocol">Name of the protocol</param>
    /// <param name="callbackRef">Name of script to call upon recieving this message</param>
    /// <param name="argv">List of arguments that will be sent to the callback</param>
    void addProtocolDefinition(string protocol, string callbackRef, params NetworkArgs[] argv);

    /// <summary>
    /// Creates and adds a protocol spec to the internal protocol map
    /// </summary>
    /// <param name="protocol">Name of the protocol</param>
    /// <param name="callbackRef">Function reference of a custom script to call upon recieving this message</param>
    /// <param name="argv">List of arguments that will be sent to the callback</param>
    /// <remarks>The function signature should be void function(RValue), where the RValue is a ds_map holding the callback arguments</remarks>
    /// <returns>Delegate that should be stored so that it does not get garbage collected before being called</returns>
    CallbackDelegate addProtocolDefinition(string protocol, CallbackDelegate callbackRef, params NetworkArgs[] argv);

    /// <summary>
    /// Creates a buffer and sends the protocol to the clientId
    /// </summary>
    /// <param name="protocol">Name of the protocol</param>
    /// <param name="clientId">Id of the client. -1 sends to everyone and 0 is the host</param>
    /// <param name="argv">List of arguments that will be sent to the callback</param>
    void sendOnlineProtocol(string protocol, int clientId = -1, params RValue[] argv);

    /// <summary>
    /// Adds the protocol to an existing protocol buffer to be called upon
    /// </summary>
    /// <param name="protocol">Name of the protocol</param>
    /// <param name="buffer">Buffer to add protocol to</param>
    /// <param name="argv">List of arguments that will be sent to the callback</param>
    /// <remarks>Under the assumption that the buffer will sent to its destination on its own, as it's an existing buffer</remarks>
    void sendOnlineProtocol(string protocol, RValue buffer, params RValue[] argv);
}
