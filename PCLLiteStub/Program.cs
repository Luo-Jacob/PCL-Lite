using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Threading;

namespace PCLLiteStub {
    internal static class Program {
        private static readonly HashSet<string> EmbeddedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
            "PCL.Core",
            "PCLCS",
            "MeloongCore",
            "MeloongCore.Wpf",
            "Microsoft.Win32.Registry",
            "Newtonsoft.Json",
            "Ookii.Dialogs.Wpf",
            "ThrottleDebounce"
        };

        private static readonly ConcurrentDictionary<string, Lazy<Assembly>> Cache =
            new ConcurrentDictionary<string, Lazy<Assembly>>(StringComparer.OrdinalIgnoreCase);

        [STAThread]
        private static int Main(string[] args) {
            AppDomain.CurrentDomain.AssemblyResolve += OnAssemblyResolve;
            Assembly core = LoadEmbedded("PCL.Core");
            if (core == null) {
                throw new FileNotFoundException("Embedded assembly PCL.Core not found.");
            }
            MethodInfo entry = core.EntryPoint;
            if (entry == null) {
                throw new EntryPointNotFoundException("PCL.Core entry point not found.");
            }
            object[] parameters = entry.GetParameters().Length == 0 ? null : new object[] { args };
            object result = entry.Invoke(null, parameters);
            return result is int code ? code : 0;
        }

        private static Assembly OnAssemblyResolve(object sender, ResolveEventArgs args) {
            string shortName = new AssemblyName(args.Name).Name;
            if (string.IsNullOrEmpty(shortName) || !EmbeddedNames.Contains(shortName)) {
                return null;
            }
            return LoadEmbedded(shortName);
        }

        private static Assembly LoadEmbedded(string logicalName) {
            return Cache.GetOrAdd(logicalName, name => new Lazy<Assembly>(() => {
                Assembly stub = typeof(Program).Assembly;
                using (Stream res = stub.GetManifestResourceStream(name)) {
                    if (res == null) return null;
                    using (GZipStream gz = new GZipStream(res, CompressionMode.Decompress))
                    using (MemoryStream ms = new MemoryStream()) {
                        gz.CopyTo(ms);
                        return Assembly.Load(ms.ToArray());
                    }
                }
            }, LazyThreadSafetyMode.ExecutionAndPublication)).Value;
        }
    }
}
