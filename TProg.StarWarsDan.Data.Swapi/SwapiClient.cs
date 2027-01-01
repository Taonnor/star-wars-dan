// <copyright file="SwapiClient.cs" company="TProg">
//       2027 Licensed under the MIT License.
// </copyright>

using TProg.StarWarsDan.Data.Swapi.Api;

namespace TProg.StarWarsDan.Data.Swapi;

/// <summary>
/// A client for accessing the Star Wars API. This class acts as a wrapper for unit tests.
/// </summary>
/// <seealso cref="ISwapiClient" />
internal sealed class SwapiClient : ISwapiClient
{
    /// <summary>
    /// The client that sends the requests.
    /// </summary>
    private readonly HttpClient httpClient = new();

    /// <summary>
    /// The disposed flag.
    /// </summary>
    private bool disposed = false;

    /// <summary>
    /// Initializes a new instance of the <see cref="SwapiClient"/> class.
    /// Sets the base address for the HTTP client to the Star Wars API.
    /// </summary>
    public SwapiClient() => this.httpClient.BaseAddress = new Uri("https://swapi.dev/api/");

    /// <inheritdoc cref="ISwapiClient.GetAsync"/>
    public Task<HttpResponseMessage> GetAsync(string endpoint) => this.httpClient.GetAsync(endpoint);

    /// <summary>
    /// Finalizes an instance of the <see cref="SwapiClient"/> class.
    /// </summary>
    ~SwapiClient()
    {
        this.Dispose(false);
    }

    /// <inheritdoc cref="IDisposable.Dispose"/>
    public void Dispose()
    {
        this.Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Releases the HTTP client.
    /// </summary>
    /// <param name="disposing"><c>true</c> to release managed resources as well; <c>false</c> when the finalizer calls.</param>
    private void Dispose(bool disposing)
    {
        if (!this.disposed)
        {
            if (disposing)
            {
                this.httpClient.Dispose();
            }

            this.disposed = true;
        }
    }
}
