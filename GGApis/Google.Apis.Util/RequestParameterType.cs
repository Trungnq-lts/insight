namespace Google.Apis.Util
{
    /// <summary>Describe the type of this parameter (Path, Query or UserDefinedQueries).</summary>
    public enum RequestParameterType
    {
        /// <summary>A path parameter which is inserted into the path portion of the request URI.</summary>
        Path,
        /// <summary>A query parameter which is inserted into the query portion of the request URI.</summary>
        Query,
        /// <summary>
        /// A group of user-defined parameters that will be added in to the query portion of the request URI. If this
        /// type is being used, the name of the RequestParameterAttirbute is meaningless.
        /// </summary>
        UserDefinedQueries
    }
}
