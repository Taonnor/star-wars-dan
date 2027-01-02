// <copyright file="ISwapiClient.cs" company="TProg">
//       2027 Licensed under the MIT License.
// </copyright>

namespace TProg.StarWarsDan.Data.Swapi.Api;

/// <summary>
/// Interface for accessing the Star Wars API.
/// </summary>
/// <seealso cref="IDisposable" />
internal interface ISwapiClient : IDisposable
{
    /// <summary>
    /// Sends a GET request to the specified endpoint.
    /// </summary>
    /// <param name="endpoint">The API endpoint to send the request to.</param>
    /// <returns>The HTTP response message.</returns>
    Task<HttpResponseMessage> GetAsync(string endpoint);
}
