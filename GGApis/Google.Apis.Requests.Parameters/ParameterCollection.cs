using Google.Apis.Util;
using System;
using System.Collections;
using System.Collections.Generic;

namespace Google.Apis.Requests.Parameters
{
    /// <summary>A collection of parameters (key value pairs). May contain duplicate keys.</summary>
    public class ParameterCollection : List<KeyValuePair<string, string>>
    {
        /// <summary>
        /// Returns all matches for the specified key. May return an empty enumeration if the key is not present.
        /// </summary>
        public IEnumerable<string> this[string key] => GetAllMatches(key);

        /// <summary>Constructs a new parameter collection.</summary>
        public ParameterCollection()
        {
        }

        /// <summary>Constructs a new parameter collection from the given collection.</summary>
        public ParameterCollection(IEnumerable<KeyValuePair<string, string>> collection)
            : base(collection)
        {
        }

        /// <summary>Adds a single parameter to this collection.</summary>
        public void Add(string key, string value)
        {
            Add(new KeyValuePair<string, string>(key, value));
        }

        /// <summary>Returns <c>true</c> if this parameter is set within the collection.</summary>
        public bool ContainsKey(string key)
        {
            key.ThrowIfNullOrEmpty("key");
            string value;
            return TryGetValue(key, out value);
        }

        /// <summary>
        /// Tries to find the a key within the specified key value collection. Returns true if the key was found.
        /// If a pair was found the out parameter value will contain the value of that pair.
        /// </summary>
        public bool TryGetValue(string key, out string value)
        {
            key.ThrowIfNullOrEmpty("key");
            using (Enumerator enumerator = GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    KeyValuePair<string, string> pair = enumerator.Current;
                    if (pair.Key.Equals(key))
                    {
                        value = pair.Value;
                        return true;
                    }
                }
            }
            value = null;
            return false;
        }

        /// <summary>
        /// Returns the value of the first matching key, or throws a KeyNotFoundException if the parameter is not
        /// present within the collection.
        /// </summary>
        public string GetFirstMatch(string key)
        {
            if (!TryGetValue(key, out string val))
            {
                throw new KeyNotFoundException("Parameter with the name '" + key + "' was not found.");
            }
            return val;
        }

        /// <summary>
        /// Returns all matches for the specified key. May return an empty enumeration if the key is not present.
        /// </summary>
        public IEnumerable<string> GetAllMatches(string key)
        {
            key.ThrowIfNullOrEmpty("key");
            using (Enumerator enumerator = GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    KeyValuePair<string, string> pair = enumerator.Current;
                    if (pair.Key.Equals(key))
                    {
                        yield return pair.Value;
                    }
                }
            }
        }

        /// <summary>
        /// Creates a parameter collection from the specified URL encoded query string.
        /// Example: 
        ///     The query string "foo=bar&amp;chocolate=cookie" would result in two parameters (foo and bar)
        ///     with the values "bar" and "cookie" set.
        /// </summary>
        public static ParameterCollection FromQueryString(string qs)
        {
            ParameterCollection collection = new ParameterCollection();
            string[] array = qs.Split('&');
            foreach (string param in array)
            {
                string[] info = param.Split('=');
                if (info.Length == 2)
                {
                    collection.Add(Uri.UnescapeDataString(info[0]), Uri.UnescapeDataString(info[1]));
                    continue;
                }
                throw new ArgumentException($"Invalid query string [{qs}]. Invalid part [{param}]");
            }
            return collection;
        }

        /// <summary>
        /// Creates a parameter collection from the specified dictionary.
        /// If the value is an enumerable, a parameter pair will be added for each value.
        /// Otherwise the value will be converted into a string using the .ToString() method.
        /// </summary>
        public static ParameterCollection FromDictionary(IDictionary<string, object> dictionary)
        {
            ParameterCollection collection = new ParameterCollection();
            foreach (KeyValuePair<string, object> pair in dictionary)
            {
                IEnumerable valueAsEnumerable = pair.Value as IEnumerable;
                if (!(pair.Value is string) && valueAsEnumerable != null)
                {
                    foreach (object value in valueAsEnumerable)
                    {
                        collection.Add(pair.Key, Utilities.ConvertToString(value));
                    }
                }
                else
                {
                    collection.Add(pair.Key, (pair.Value == null) ? null : Utilities.ConvertToString(pair.Value));
                }
            }
            return collection;
        }
    }
}
