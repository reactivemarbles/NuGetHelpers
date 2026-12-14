// Copyright (c) 2019-2024 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using NuGet.Frameworks;

namespace ReactiveMarbles.NuGet.Helpers.Tests;

/// <summary>
/// Tests for <see cref="NuGetFrameworkHelper"/>.
/// </summary>
public class NuGetFrameworkHelperTests
{
    /// <summary>
    /// Verifies that a modern framework name maps to the framework NuGet itself parses from it.
    /// </summary>
    /// <param name="name">The framework folder name.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("net8.0")]
    [Arguments("net9.0")]
    [Arguments("net9.0-android")]
    [Arguments("net9.0-ios")]
    [Arguments("net10.0")]
    [Arguments("net10.0-android")]
    [Arguments("net10.0-ios")]
    [Arguments("net11.0")]
    [Arguments("net11.0-android")]
    [Arguments("net11.0-ios")]
    public async Task ToFrameworks_ModernName_MatchesNuGetParsing(string name)
    {
        var frameworks = name.ToFrameworks() ?? [];

        await Assert.That(frameworks.Count).IsEqualTo(1);
        await Assert.That(frameworks[0]).IsEqualTo(NuGetFramework.ParseFolder(name));
    }

    /// <summary>
    /// Verifies that current .NET frameworks take their reference assemblies from the targeting pack.
    /// </summary>
    /// <param name="name">The framework folder name.</param>
    /// <param name="version">The expected targeting pack version.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("net10.0", "10.0.0")]
    [Arguments("net11.0", "11.0.0")]
    public async Task GetSupportLibraries_ModernFramework_UsesTargetingPack(string name, string version)
    {
        var libraries = NuGetFramework.ParseFolder(name).GetSupportLibraries().ToList();

        await Assert.That(libraries.Count).IsEqualTo(1);
        await Assert.That(libraries[0].Id).IsEqualTo("Microsoft.NETCore.App.Ref");
        await Assert.That(libraries[0].Version.ToNormalizedString()).IsEqualTo(version);
    }
}
