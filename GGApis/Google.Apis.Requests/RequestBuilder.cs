using Google.Apis.Logging;
using Google.Apis.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;

namespace Google.Apis.Requests
{
    /// <summary>Utility class for building a URI using <see cref="M:Google.Apis.Requests.RequestBuilder.BuildUri" /> or a HTTP request using 
    /// <see cref="M:Google.Apis.Requests.RequestBuilder.CreateRequest" /> from the query and path parameters of a REST call.</summary>
    public class RequestBuilder
    {
        private static readonly ILogger Logger;

        /// <summary>Pattern to get the groups that are part of the path.</summary>
        private static Regex PathParametersPattern;

        /// <summary>Supported HTTP methods.</summary> 
        private static IEnumerable<string> SupportedMethods;

        /// <summary>The HTTP method used for this request.</summary> 
        private string method;

        /// <summary>Operator list that can appear in the path argument.</summary>
        private const string OPERATORS = "+#./;?&|!@=";

        /// <summary>
        /// A dictionary containing the parameters which will be inserted into the path of the URI. These parameters 
        /// will be substituted into the URI path where the path contains "{key}". See 
        /// http://tools.ietf.org/html/rfc6570 for more information.
        /// </summary>
        private IDictionary<string, IList<string>> PathParameters
        {
            get;
            set;
        }

        /// <summary>
        /// A dictionary containing the parameters which will apply to the query portion of this request.
        /// </summary>
        private List<KeyValuePair<string, string>> QueryParameters
        {
            get;
            set;
        }

        /// <summary>The base URI for this request (usually applies to the service itself).</summary>
        public Uri BaseUri
        {
            get;
            set;
        }

        /// <summary>
        /// The path portion of this request. It's appended to the <see cref="P:Google.Apis.Requests.RequestBuilder.BaseUri" /> and the parameters are 
        /// substituted from the <see cref="P:Google.Apis.Requests.RequestBuilder.PathParameters" /> dictionary.
        /// </summary>
        public string Path
        {
            get;
            set;
        }

        /// <summary>The HTTP method used for this request (such as GET, PUT, POST, etc...).</summary>
        /// <remarks>The default Value is <see cref="F:Google.Apis.Http.HttpConsts.Get" />.</remarks>
        public string Method
        {
            get
            {
                return method;
            }
            set
            {
                if (!SupportedMethods.Contains(value))
                {
                    throw new ArgumentOutOfRangeException("Method");
                }
                method = value;
            }
        }

        static RequestBuilder()
        {
            Logger = ApplicationContext.Logger.ForType<RequestBuilder>();
            PathParametersPattern = new Regex("{[^{}]*}*");
            SupportedMethods = new List<string>
            {
                "GET",
                "POST",
                "PUT",
                "DELETE",
                "PATCH"
            };
            UriPatcher.PatchUriQuirks();
        }

        /// <summary>Construct a new request builder.</summary> 
        /// TODO(peleyal): Consider using the Factory pattern here.
        public RequestBuilder()
        {
            PathParameters = new Dictionary<string, IList<string>>();
            QueryParameters = new List<KeyValuePair<string, string>>();
            Method = "GET";
        }

        /// <summary>Constructs a Uri as defined by the parts of this request builder.</summary> 
        public Uri BuildUri()
        {
            StringBuilder restPath = BuildRestPath();
            if (QueryParameters.Count > 0)
            {
                restPath.Append(restPath.ToString().Contains("?") ? "&" : "?");
                restPath.Append(string.Join("&", QueryParameters.Select((KeyValuePair<string, string> x) => (!string.IsNullOrEmpty(x.Value)) ? $"{Uri.EscapeDataString(x.Key)}={Uri.EscapeDataString(x.Value)}" : Uri.EscapeDataString(x.Key)).ToArray()));
            }
            return UriJoin(BaseUri, restPath.ToString());
        }

        private Uri UriJoin(Uri baseUri, string path)
        {
            if (path == "")
            {
                return baseUri;
            }
            string baseUriStr = baseUri.AbsoluteUri;
            if (path.StartsWith("/"))
            {
                baseUriStr = Regex.Replace(baseUriStr, "^([^:]+://[^/]+)/.*$", "$1");
            }
            else if (!path.StartsWith("?") && !path.StartsWith("#"))
            {
                while (!baseUriStr.EndsWith("/"))
                {
                    baseUriStr = baseUriStr.Substring(0, baseUriStr.Length - 1);
                }
            }
            return new Uri(baseUriStr + path);
        }

        /// <summary>
        /// Builds the REST path string builder based on <see cref="P:Google.Apis.Requests.RequestBuilder.PathParameters" /> and the URI template spec
        /// http://tools.ietf.org/html/rfc6570.
        /// </summary>
        /// <returns></returns>
        private StringBuilder BuildRestPath()
        {
            if (string.IsNullOrEmpty(Path))
            {
                return new StringBuilder(string.Empty);
            }
            StringBuilder restPath = new StringBuilder(Path);
            foreach (object item in PathParametersPattern.Matches(restPath.ToString()))
            {
                string matchStr = item.ToString();
                string content = matchStr.Substring(1, matchStr.Length - 2);
                string op = string.Empty;
                if ("+#./;?&|!@=".Contains(content[0].ToString()))
                {
                    op = content[0].ToString();
                    content = content.Substring(1);
                }
                StringBuilder newContent = new StringBuilder();
                string[] parameters = content.Split(',');
                for (int index = 0; index < parameters.Length; index++)
                {
                    string parameterName = parameters[index];
                    bool containStar = false;
                    int numOfChars = 0;
                    if (parameterName[parameterName.Length - 1] == '*')
                    {
                        containStar = true;
                        parameterName = parameterName.Substring(0, parameterName.Length - 1);
                    }
                    if (parameterName.Contains(":"))
                    {
                        if (!int.TryParse(parameterName.Substring(parameterName.IndexOf(":") + 1), out numOfChars))
                        {
                            throw new ArgumentException($"Can't parse number after ':' in Path \"{Path}\". Parameter is \"{parameterName}\"", Path);
                        }
                        parameterName = parameterName.Substring(0, parameterName.IndexOf(":"));
                    }
                    string joiner = op;
                    string start = op;
                    switch (op)
                    {
                        case "+":
                            start = ((index == 0) ? "" : ",");
                            joiner = ",";
                            break;
                        case ".":
                            if (!containStar)
                            {
                                joiner = ",";
                            }
                            break;
                        case "/":
                            if (!containStar)
                            {
                                joiner = ",";
                            }
                            break;
                        case "#":
                            start = ((index == 0) ? "#" : ",");
                            joiner = ",";
                            break;
                        case "?":
                            start = ((index == 0) ? "?" : "&") + parameterName + "=";
                            joiner = ",";
                            if (containStar)
                            {
                                joiner = "&" + parameterName + "=";
                            }
                            break;
                        case "&":
                        case ";":
                            start = op + parameterName + "=";
                            joiner = ",";
                            if (containStar)
                            {
                                joiner = op + parameterName + "=";
                            }
                            break;
                        default:
                            if (index > 0)
                            {
                                start = ",";
                            }
                            joiner = ",";
                            break;
                    }
                    if (!PathParameters.ContainsKey(parameterName))
                    {
                        throw new ArgumentException($"Path \"{Path}\" misses a \"{parameterName}\" parameter", Path);
                    }
                    string value2 = string.Join(joiner, PathParameters[parameterName]);
                    if (numOfChars != 0 && numOfChars < value2.Length)
                    {
                        value2 = value2.Substring(0, numOfChars);
                    }
                    if (op != "+" && op != "#" && PathParameters[parameterName].Count == 1)
                    {
                        value2 = Uri.EscapeDataString(value2);
                    }
                    value2 = start + value2;
                    newContent.Append(value2);
                }
                if (op == ";")
                {
                    if (newContent[newContent.Length - 1] == '=')
                    {
                        newContent = newContent.Remove(newContent.Length - 1, 1);
                    }
                    newContent = newContent.Replace("=;", ";");
                }
                restPath = restPath.Replace(matchStr, newContent.ToString());
            }
            return restPath;
        }

        /// <summary>Adds a parameter value.</summary> 
        /// <param name="type">Type of the parameter (must be 'Path' or 'Query').</param>
        /// <param name="name">Parameter name.</param>
        /// <param name="value">Parameter value.</param>
        public void AddParameter(RequestParameterType type, string name, string value)
        {
            name.ThrowIfNull("name");
            if (value == null)
            {
                Logger.Warning("Add parameter should not get null values. type={0}, name={1}", type, name);
                return;
            }
            switch (type)
            {
                case RequestParameterType.Path:
                    if (!PathParameters.ContainsKey(name))
                    {
                        PathParameters[name] = new List<string>
                    {
                        value
                    };
                    }
                    else
                    {
                        PathParameters[name].Add(value);
                    }
                    break;
                case RequestParameterType.Query:
                    QueryParameters.Add(new KeyValuePair<string, string>(name, value));
                    break;
                default:
                    throw new ArgumentOutOfRangeException("type");
            }
        }

        /// <summary>Creates a new HTTP request message.</summary> 
        public HttpRequestMessage CreateRequest()
        {
            return new HttpRequestMessage(new HttpMethod(Method), BuildUri());
        }
    }
}
