using System;

namespace Google.Apis.Testing
{
    /// <summary>
    /// Marker Attribute to indicate a Method/Class/Property has been made more visible for purpose of testing.
    /// Mark the member as internal and make the testing assembly a friend using
    /// <code>[assembly: InternalsVisibleTo("Full.Name.Of.Testing.Assembly")]</code>
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field)]
    public class VisibleForTestOnly : Attribute
    {
    }
}
