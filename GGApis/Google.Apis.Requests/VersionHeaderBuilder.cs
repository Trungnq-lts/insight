using Google.Apis.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Versioning;

namespace Google.Apis.Requests
{
    /// <summary>
    /// Helps build version strings for the x-goog-api-client header.
    /// The value is a space-separated list of name/value pairs, where the value
    /// should be a semantic version string. Names must be unique.
    /// </summary>
    public sealed class VersionHeaderBuilder
    {
        private static readonly Lazy<string> s_environmentVersion = new Lazy<string>(GetEnvironmentVersion);

        /// <summary>
        /// The name of the header to set.
        /// </summary>
        public const string HeaderName = "x-goog-api-client";

        private readonly List<string> _names = new List<string>();

        private readonly List<string> _values = new List<string>();

        /// <summary>
        /// Appends the given name/version string to the list.
        /// </summary>
        /// <param name="name">The name. Must not be null or empty, or contain a space or a slash.</param>
        /// <param name="version">The version. Must not be null, or contain a space or a slash.</param>
        public VersionHeaderBuilder AppendVersion(string name, string version)
        {
            name.ThrowIfNull("name");
            version.ThrowIfNull("version");
            CheckArgument(name.Length > 0 && !name.Contains(" ") && !name.Contains("/"), "name", "Invalid name: " + name);
            CheckArgument(!version.Contains(" ") && !version.Contains("/"), "version", "Invalid version: " + version);
            CheckArgument(!_names.Contains(name), "name", "Names in version headers must be unique");
            _names.Add(name);
            _values.Add(version);
            return this;
        }

        private static void CheckArgument(bool condition, string paramName, string message)
        {
            if (!condition)
            {
                throw new ArgumentException(message, paramName);
            }
        }

        /// <summary>
        /// Appends a name/version string, taking the version from the version of the assembly
        /// containing the given type.
        /// </summary>
        public VersionHeaderBuilder AppendAssemblyVersion(string name, Type type)
        {
            return AppendVersion(name, FormatAssemblyVersion(type));
        }

        /// <summary>
        /// Appends the .NET environment information to the list.
        /// </summary>
        public VersionHeaderBuilder AppendDotNetEnvironment()
        {
            return AppendVersion("gl-dotnet", s_environmentVersion.Value);
        }

        private static string GetEnvironmentVersion()
        {
            string systemEnvironmentVersion = FormatVersion(Environment.Version);
            return GetEntryAssemblyVersionOrNull() ?? systemEnvironmentVersion ?? "";
        }

        private static string GetEntryAssemblyVersionOrNull()
        {
            try
            {
                MethodInfo getEntryAssemblyMethod = typeof(Assembly).GetTypeInfo().DeclaredMethods.Where((MethodInfo m) => m.Name == "GetEntryAssembly" && m.IsStatic && m.GetParameters().Length == 0 && m.ReturnType == typeof(Assembly)).FirstOrDefault();
                if (getEntryAssemblyMethod == null)
                {
                    return null;
                }
                string frameworkName = ((Assembly)getEntryAssemblyMethod.Invoke(null, new object[0]))?.GetCustomAttribute<TargetFrameworkAttribute>()?.FrameworkName;
                return (frameworkName == null) ? null : FormatVersion(new FrameworkName(frameworkName).Version);
            }
            catch
            {
                return null;
            }
        }

        private static string FormatAssemblyVersion(Type type)
        {
            Assembly assembly = type.GetTypeInfo().Assembly;
            string info = assembly.GetCustomAttributes<AssemblyInformationalVersionAttribute>().FirstOrDefault()?.InformationalVersion;
            if (info != null)
            {
                return info;
            }
            string file = assembly.GetCustomAttributes<AssemblyFileVersionAttribute>().FirstOrDefault()?.Version;
            if (file != null)
            {
                return string.Join(".", file.Split('.').Take(3));
            }
            return FormatVersion(assembly.GetName().Version);
        }

        private static string FormatVersion(Version version)
        {
            if (!(version != null))
            {
                return "";
            }
            return $"{version.Major}.{version.Minor}.{((version.Build != -1) ? version.Build : 0)}";
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return string.Join(" ", _names.Zip(_values, (string name, string value) => name + "/" + value));
        }

        /// <summary>
        /// Clones this VersionHeaderBuilder, creating an independent copy with the same names/values.
        /// </summary>
        /// <returns>A clone of this builder.</returns>
        public VersionHeaderBuilder Clone()
        {
            VersionHeaderBuilder versionHeaderBuilder = new VersionHeaderBuilder();
            versionHeaderBuilder._names.AddRange(_names);
            versionHeaderBuilder._values.AddRange(_values);
            return versionHeaderBuilder;
        }
    }
}
