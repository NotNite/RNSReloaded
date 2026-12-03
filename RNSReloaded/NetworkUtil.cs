using Reloaded.Hooks.Definitions;
using Reloaded.Mod.Interfaces.Internal;
using RNSReloaded.Interfaces;
using RNSReloaded.Interfaces.Structs;
using System.Drawing;

namespace RNSReloaded;

public unsafe class NetworkUtil : INetworkUtil {
    private readonly IRNSReloaded rnsReloaded;
    private readonly WeakReference<IReloadedHooks> hooksRef;
    private readonly ILoggerV1 logger;

    private readonly List<Tuple<string, RValue, NetworkArgs[]>> customOnlineProtocols = [];
    private IHook<ScriptDelegate>? addOnlineProtocolHook;
    private IHook<RoutineDelegate>? bypassScriptExistsHook;
    private IHook<RoutineDelegate>? callCustomFunctionHook;

    public NetworkUtil(IRNSReloaded rnsReloaded, WeakReference<IReloadedHooks> hooksRef, ILoggerV1 logger) {
        this.rnsReloaded = rnsReloaded;
        this.hooksRef = hooksRef;
        this.logger = logger;

        this.rnsReloaded.OnReady += () => {
            if (!this.rnsReloaded.addScriptHook("protobuild_set_dest", this.AddOnlineProtocolDetour, out this.addOnlineProtocolHook)) {
                this.logger.PrintMessage("RNSReloaded.NetworkUtil: Failed to hook protobuild_set_dest", Color.Red);
            }

            if (!this.rnsReloaded.addRoutineHook("script_exists", this.BypassScriptExistsDetour, out this.bypassScriptExistsHook)) {
                this.logger.PrintMessage("RNSReloaded.NetworkUtil: Failed to hook script_exists", Color.Red);
            }

            if (!this.rnsReloaded.addRoutineHook("script_execute", this.CallCustomFunctionDetour, out this.callCustomFunctionHook)) {
                this.logger.PrintMessage("RNSReloaded.NetworkUtil: Failed to hook script_execute", Color.Red);
            }
        };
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

    private void BypassScriptExistsDetour(RValue* returnValue, CInstance* self, CInstance* other, int argc, RValue* argv) {
        if (argv[0].Type == RValueType.Int64) {
            *returnValue = new(true);
            return;
        }
        this.bypassScriptExistsHook?.OriginalFunction.Invoke(returnValue, self, other, argc, argv);
    }

    private void CallCustomFunctionDetour(RValue* returnValue, CInstance* self, CInstance* other, int argc, RValue* argv) {
        if (argv[0].Type == RValueType.Int64) {
            if (this.hooksRef.TryGetTarget(out var hooks)) {
                var function = hooks.CreateWrapper<INetworkUtil.CallbackDelegate>(argv[0].ToLong(), out _);
                function(argv[1]);
            }
            return;
        }
        this.callCustomFunctionHook?.OriginalFunction.Invoke(returnValue, self, other, argc, argv);
    }

    public void addProtocolDefinition(string protocol, string callbackRef, params NetworkArgs[] argv) {
        var asset = this.rnsReloaded.ExecuteCodeFunction("asset_get_index", null, null, [callbackRef]);
        if (asset.HasValue) {
            this.customOnlineProtocols.Add(new(protocol, asset.Value, argv));
        } else {
            this.logger.PrintMessage("RNSReloaded.NetworkUtil: Failed to get asset of " + callbackRef, Color.Red);
        }
    }

    public INetworkUtil.CallbackDelegate addProtocolDefinition(string protocol, INetworkUtil.CallbackDelegate callbackRef, params NetworkArgs[] argv) {
        if (this.hooksRef.TryGetTarget(out var hooks)) {
            var wrapper = hooks.CreateReverseWrapper(callbackRef);
            RValue callbackAddress = new(wrapper.NativeFunctionPtr);

            this.customOnlineProtocols.Add(new(protocol, callbackAddress, argv));
        }
        return callbackRef;
    }

    public RValue? createProtocolBuffer(string protocol, params RValue[] argv) {
        RValue[] args = [protocol];
        var buffer = this.rnsReloaded.ExecuteScript("protobuild_buffer", null, null, args);

        if (buffer.HasValue) {
            args = [buffer.Value, protocol, ..argv];
            this.rnsReloaded.ExecuteScript("protobuild_encode_direct", null, null, args);


        } else {
            this.logger.PrintMessage("Unable to allocate buffer for protocol: " + protocol, Color.Red);
        }

        return buffer;
    }

    public void addProtocolToBuffer(string protocol, RValue existingBuffer, params RValue[] argv) {
        RValue[] args = [existingBuffer];

        if (!(bool)this.rnsReloaded.ExecuteCodeFunction("buffer_exists", null, null, args)!.Value) {
            this.logger.PrintMessage("Unable to find buffer: " + existingBuffer, Color.Red);

            return;
        }

        args = [existingBuffer, protocol];
        this.rnsReloaded.ExecuteScript("protobuild_buffer_extend", null, null, args);

        args = [existingBuffer, protocol, ..argv];
        this.rnsReloaded.ExecuteScript("protobuild_encode_direct", null, null, args);
    }

    public void sendProtocolBuffer(RValue existingBuffer, params int[] clientIds) {

        RValue[] args = [existingBuffer];
        this.rnsReloaded.ExecuteScript("protobuild_buffer_end", null, null, args);
        if (clientIds.Length == 0) {
            var bufferSize = this.rnsReloaded.ExecuteCodeFunction("buffer_get_size", null, null, [existingBuffer])!.Value;

            args = [existingBuffer, bufferSize];
            this.rnsReloaded.ExecuteScript("scr_socket_send_tcp_to_other_clients", null, null, args);
        } else {
            foreach (var client in clientIds) {
                args = [client, existingBuffer];
                this.rnsReloaded.ExecuteScript("scr_socket_send_tcp_to_client", null, null, args);
            }
        }

        args = [existingBuffer];
        this.rnsReloaded.ExecuteCodeFunction("buffer_delete", null, null, args);
    }
}
