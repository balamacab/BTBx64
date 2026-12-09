// BTBx64 API v1 compile-only declarations. NOT a runtime host.
// Compile as GamingFer.BTB.Plugins.dll, version 0.0.0.0, unsigned.
// Never distribute this DLL in a plugin package or install it into BTB.
using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

[assembly: AssemblyVersion("0.0.0.0")]
[assembly: AssemblyDescription("BTBx64 API v1 COMPILE-ONLY reference; NOT a runtime host")]

namespace GamingFer.BTB.Plugins
{
    public interface IPluginV1
    {
        string Id { get; }
        int ApiVersion { get; }
        void Register(PluginContext context);
    }

    public sealed class PluginContext
    {
        private PluginContext() { throw ReferenceOnly(); }
        private static NotSupportedException ReferenceOnly()
        {
            return new NotSupportedException("Compile-only BTBx64 reference. Use the real compatible runtime host.");
        }

        public bool TryGetService(string serviceId, int majorVersion, out object service) { throw ReferenceOnly(); }
        public Form Owner { get { throw ReferenceOnly(); } }
        public string BaseDirectory { get { throw ReferenceOnly(); } }
        public void AddMenuItem(string group, string text, EventHandler click) { throw ReferenceOnly(); }
        public void AddToolbarButton(string name, string text, Image icon, EventHandler click) { throw ReferenceOnly(); }

        // Reserved native migration entry points; NOT general extension APIs.
        public void AdoptOriginalRally() { throw ReferenceOnly(); }
        public void AdoptOriginalImportStage() { throw ReferenceOnly(); }
        public void AdoptOriginalGenerateTopography() { throw ReferenceOnly(); }
        public void AdoptNativeCommand(string commandId) { throw ReferenceOnly(); }
    }

    // Host bootstrap, NOT for plugin authors to invoke.
    public static class Host
    {
        public const int ApiVersion = 1;
        public static void Install(object owner)
        {
            throw new NotSupportedException("Compile-only BTBx64 reference is not a host.");
        }
    }
}
