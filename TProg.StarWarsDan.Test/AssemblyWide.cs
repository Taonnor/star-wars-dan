// <copyright file="AssemblyWide.cs" company="TProg">
//       2026 Licensed under the MIT License.
// </copyright>

using TProg.Framework.Testing;

namespace TProg.StarWarsDan.Test;

/// <summary>
/// Starts the WPF application that the tests of this assembly share.
/// </summary>
/// <seealso cref="TestApplicationSetUp" />
[SetUpFixture]
public sealed class AssemblyWide : TestApplicationSetUp
{
}
