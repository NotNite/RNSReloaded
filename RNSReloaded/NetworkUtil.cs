using Reloaded.Hooks.Definitions;
using Reloaded.Mod.Interfaces.Internal;
using RNSReloaded.Interfaces;
using RNSReloaded.Interfaces.Structs;
using System.Drawing;

namespace RNSReloaded;

public unsafe class NetworkUtil : INetworkUtil {
    private readonly IRNSReloaded rnsReloaded;
    private readonly ILoggerV1 logger;

    private readonly List<Tuple<string, RValue, NetworkArgs[]>> customOnlineProtocols = [];
    private IHook<ScriptDelegate>? addOnlineProtocolHook;

    public NetworkUtil(IRNSReloaded rnsReloaded, ILoggerV1 logger) {
        this.rnsReloaded = rnsReloaded;
        this.logger = logger;

        this.rnsReloaded.OnReady += () => {
            if (!this.rnsReloaded.addScriptHook("protobuild_set_dest", this.AddOnlineProtocolDetour, out this.addOnlineProtocolHook)) {
                this.logger.PrintMessage("RNSReloaded: Failed to hook protobuild_set_dest", Color.Red);
            }
        };
    }

    public void addOnlineProtocol(string protocol, RValue callbackRef) {
        _ = this.customOnlineProtocols.Append(new(protocol, callbackRef, []));
    }

    public void addOnlineProtocol(string protocol, RValue callbackRef, NetworkArgs[] argv) {
        _ = this.customOnlineProtocols.Append(new(protocol, callbackRef, argv));
    }

    private RValue* AddOnlineProtocolDetour(CInstance* self, CInstance* other, RValue* returnValue, int argc, RValue** argv) {
        returnValue = this.addOnlineProtocolHook!.OriginalFunction(self, other, returnValue, argc, argv);

        if (argv[0]->ToLong() == 2) { // Destination(2) is the only one that allows host and client to call
            foreach ((var name, var callback, var args) in this.customOnlineProtocols) {
                this.rnsReloaded.ExecuteScript("protobuild_add_msg", self, other, [name, callback]);

                foreach (var arg in args) {
                    this.rnsReloaded.ExecuteScript("protobuild_msg_add_value", self, other, [name, arg.Name, (int) arg.Type, arg.Default]);
                }
            }
        }

        return returnValue;
    }

    public void callOnlineProtocol(string protocol) {
        RValue[] args = [protocol];
        var buffer = this.rnsReloaded.ExecuteScript("protobuild_buffer", null, null, args);

        if (buffer.HasValue) {
            args = [buffer.Value, protocol];
            this.rnsReloaded.ExecuteScript("protobuild_encode_direct", null, null, args);

            args = [buffer.Value];
            this.rnsReloaded.ExecuteScript("protobuild_buffer_end", null, null, args);

            var bufferSize = this.rnsReloaded.ExecuteCodeFunction("buffer_get_size", null, null, [buffer.Value])!.Value;

            args = [buffer.Value, bufferSize];
            this.rnsReloaded.ExecuteScript("scr_socket_send_tcp_to_other_clients", null, null, args);

            args = [buffer.Value];
            this.rnsReloaded.ExecuteCodeFunction("buffer_delete", null, null, args);
        } else {
            this.logger.PrintMessage("Unable to allocate buffer for protocol: " + protocol, Color.Red);
        }
    }

    public void callOnlineProtocol(string protocol, RValue[] argv) {
        RValue[] args = [protocol];
        var buffer = this.rnsReloaded.ExecuteScript("protobuild_buffer", null, null, args);

        if (buffer.HasValue) {
            args = [buffer.Value, protocol, ..argv];
            this.rnsReloaded.ExecuteScript("protobuild_encode_direct", null, null, args);

            args = [buffer.Value];
            this.rnsReloaded.ExecuteScript("protobuild_buffer_end", null, null, args);

            var bufferSize = this.rnsReloaded.ExecuteCodeFunction("buffer_get_size", null, null, [buffer.Value])!.Value;

            args = [buffer.Value, bufferSize];
            this.rnsReloaded.ExecuteScript("scr_socket_send_tcp_to_other_clients", null, null, args);

            args = [buffer.Value];
            this.rnsReloaded.ExecuteCodeFunction("buffer_delete", null, null, args);
        } else {
            this.logger.PrintMessage("Unable to allocate buffer for protocol: " + protocol, Color.Red);
        }
    }

    public void callOnlineProtocol(string protocol, RValue buffer) {
        RValue[] args = [buffer, protocol];
        this.rnsReloaded.ExecuteScript("protobuild_buffer_extend", null, null, args);

        this.rnsReloaded.ExecuteScript("protobuild_encode_direct", null, null, args);
    }

    public void callOnlineProtocol(string protocol, RValue buffer, RValue[] argv) {
        RValue[] args = [buffer, protocol];
        this.rnsReloaded.ExecuteScript("protobuild_buffer_extend", null, null, args);

        args = [buffer, protocol, ..argv];
        this.rnsReloaded.ExecuteScript("protobuild_encode_direct", null, null, args);
    }
}
