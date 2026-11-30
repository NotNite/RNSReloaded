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
    /// <param name="callbackRef">Asset of the script to call upon recieving this message</param>
    void addOnlineProtocol(string protocol, RValue callbackRef);

    /// <summary>
    /// Creates and adds a protocol spec to the internal protocol map
    /// </summary>
    /// <param name="protocol">Name of the protocol</param>
    /// <param name="callbackRef">Asset of the script to call upon recieving this message</param>
    /// <param name="argv">List of arguments that will be sent to the callback</param>
    void addOnlineProtocol(string protocol, RValue callbackRef, NetworkArgs[] argv);

    /// <summary>
    /// Creates a buffer and sends the protocol to everyone else
    /// </summary>
    /// <param name="protocol">Name of the protocol</param>
    void callOnlineProtocol(string protocol);

    /// <summary>
    /// Creates a buffer and sends the protocol to everyone else
    /// </summary>
    /// <param name="protocol">Name of the protocol</param>
    /// <param name="argv">List of arguments that will be sent to the callback</param>
    void callOnlineProtocol(string protocol, RValue[] argv);

    /// <summary>
    /// Adds the protocol to an existing protocol buffer
    /// </summary>
    /// <param name="protocol">Name of the protocol</param>
    /// <param name="buffer">Buffer to add protocol to</param>
    void callOnlineProtocol(string protocol, RValue buffer);

    /// <summary>
    /// Adds the protocol to an existing protocol buffer
    /// </summary>
    /// <param name="protocol">Name of the protocol</param>
    /// <param name="buffer">Buffer to add protocol to</param>
    /// <param name="argv">List of arguments that will be sent to the callback</param>
    void callOnlineProtocol(string protocol, RValue buffer, RValue[] argv);


}
