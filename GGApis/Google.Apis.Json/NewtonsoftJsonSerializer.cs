using Google.Apis.Util;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Google.Apis.Json
{
    /// <summary>Class for serialization and deserialization of JSON documents using the Newtonsoft Library.</summary>
    public class NewtonsoftJsonSerializer : IJsonSerializer, ISerializer
    {
        private readonly JsonSerializerSettings settings;

        private readonly JsonSerializer serializer;

        /// <summary>The default instance of the Newtonsoft JSON Serializer, with default settings.</summary>
        public static NewtonsoftJsonSerializer Instance
        {
            get;
        } = new NewtonsoftJsonSerializer();


        /// <inheritdoc />
        public string Format => "json";

        /// <summary>
        /// Constructs a new instance with the default serialization settings, equivalent to <see cref="P:Google.Apis.Json.NewtonsoftJsonSerializer.Instance" />.
        /// </summary>
        public NewtonsoftJsonSerializer()
            : this(CreateDefaultSettings())
        {
        }

        /// <summary>
        /// Constructs a new instance with the given settings.
        /// </summary>
        /// <param name="settings">The settings to apply when serializing and deserializing. Must not be null.</param>
        public NewtonsoftJsonSerializer(JsonSerializerSettings settings)
        {
            settings.ThrowIfNull("settings");
            this.settings = settings;
            serializer = JsonSerializer.Create(settings);
        }

        /// <summary>
        /// Creates a new instance of <see cref="T:Newtonsoft.Json.JsonSerializerSettings" /> with the same behavior
        /// as the ones used in <see cref="P:Google.Apis.Json.NewtonsoftJsonSerializer.Instance" />. This method is expected to be used to construct
        /// settings which are then passed to <see cref="M:Google.Apis.Json.NewtonsoftJsonSerializer.#ctor(Newtonsoft.Json.JsonSerializerSettings)" />.
        /// </summary>
        /// <returns>A new set of default settings.</returns>
        public static JsonSerializerSettings CreateDefaultSettings()
        {
            return new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore,
                MetadataPropertyHandling = MetadataPropertyHandling.Ignore,
                ContractResolver = new NewtonsoftJsonContractResolver()
            };
        }

        /// <inheritdoc />
        public void Serialize(object obj, Stream target)
        {
            using (StreamWriter writer = new StreamWriter(target))
            {
                if (obj == null)
                {
                    obj = string.Empty;
                }
                serializer.Serialize(writer, obj);
            }
        }

        /// <inheritdoc />
        public string Serialize(object obj)
        {
            using (TextWriter tw = new StringWriter())
            {
                if (obj == null)
                {
                    obj = string.Empty;
                }
                serializer.Serialize(tw, obj);
                return tw.ToString();
            }
        }

        /// <inheritdoc />
        public T Deserialize<T>(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return default(T);
            }
            return JsonConvert.DeserializeObject<T>(input, settings);
        }

        /// <inheritdoc />
        public object Deserialize(string input, Type type)
        {
            if (string.IsNullOrEmpty(input))
            {
                return null;
            }
            return JsonConvert.DeserializeObject(input, type, settings);
        }

        /// <inheritdoc />
        public T Deserialize<T>(Stream input)
        {
            using (StreamReader streamReader = new StreamReader(input))
            {
                return (T)serializer.Deserialize(streamReader, typeof(T));
            }
        }

        /// <summary>
        /// Deserializes the given stream but reads from it asynchronously, observing the given cancellation token.
        /// Note that this means the complete JSON is read before it is deserialized into objects.
        /// </summary>
        /// <typeparam name="T">The type to convert to.</typeparam>
        /// <param name="input">The stream to read from.</param>
        /// <param name="cancellationToken">Cancellation token for the operation.</param>
        /// <returns>The deserialized object.</returns>
        public async Task<T> DeserializeAsync<T>(Stream input, CancellationToken cancellationToken)
        {
            using (StreamReader streamReader = new StreamReader(input))
            {
                using (JsonTextReader reader = new JsonTextReader(new StringReader(await streamReader.ReadToEndAsync().WithCancellationToken(cancellationToken).ConfigureAwait(continueOnCapturedContext: false))))
                {
                    return (T)serializer.Deserialize(reader, typeof(T));
                }
            }
        }
    }
}
